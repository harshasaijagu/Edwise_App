using EdWise.Api.Data;
using EdWise.Api.Domain.Entities;
using EdWise.Api.Dtos.Courses;
using EdWise.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EdWise.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly EnrollmentLifecycleService _enrollmentLifecycleService;

    public CoursesController(AppDbContext dbContext, EnrollmentLifecycleService enrollmentLifecycleService)
    {
        _dbContext = dbContext;
        _enrollmentLifecycleService = enrollmentLifecycleService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseReadDto>>> GetCourses()
    {
        var courseEntities = await _dbContext.Courses
            .Include(c => c.Offerings)
            .ThenInclude(o => o.Enrollments)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        var courses = courseEntities.Select(ToReadDto).ToList();
        return Ok(courses);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CourseReadDto>> GetCourseById(int id)
    {
        var course = await _dbContext.Courses
            .Include(c => c.Offerings)
            .ThenInclude(o => o.Enrollments)
            .FirstOrDefaultAsync(c => c.CourseId == id);

        if (course is null)
        {
            return NotFound(new { message = "Course not found." });
        }

        return Ok(ToReadDto(course));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/offerings")]
    public async Task<ActionResult<CourseOfferingSummaryDto>> CreateOffering(int id, [FromBody] CourseOfferingCreateDto request)
    {
        if (!TryParseTerm(request.Term, out var term))
        {
            return BadRequest(new { message = "Invalid term. Allowed values: Spring, Summer, Fall." });
        }

        if (request.EndsOn <= request.StartsOn)
        {
            return BadRequest(new { message = "EndsOn must be after StartsOn." });
        }

        var courseExists = await _dbContext.Courses.AnyAsync(c => c.CourseId == id);
        if (!courseExists)
        {
            return NotFound(new { message = "Course not found." });
        }

        var duplicateExists = await _dbContext.CourseOfferings
            .AnyAsync(o => o.CourseId == id && o.Term == term && o.Year == request.Year);
        if (duplicateExists)
        {
            return BadRequest(new { message = "An offering already exists for this course, term, and year." });
        }

        var offering = new CourseOffering
        {
            CourseId = id,
            Term = term,
            Year = request.Year,
            Capacity = request.Capacity,
            StartsOn = request.StartsOn,
            EndsOn = request.EndsOn,
            IsEnrollmentOpen = request.IsEnrollmentOpen
        };

        _dbContext.CourseOfferings.Add(offering);
        await _dbContext.SaveChangesAsync();

        var dto = await GetOfferingSummaryDtoAsync(offering.CourseOfferingId);
        if (dto is null)
        {
            return StatusCode(500, new { message = "Failed to load created offering." });
        }

        return Ok(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}/offerings/{offeringId:int}")]
    public async Task<ActionResult<CourseOfferingSummaryDto>> UpdateOffering(int id, int offeringId, [FromBody] CourseOfferingUpdateDto request)
    {
        if (!TryParseTerm(request.Term, out var term))
        {
            return BadRequest(new { message = "Invalid term. Allowed values: Spring, Summer, Fall." });
        }

        if (request.EndsOn <= request.StartsOn)
        {
            return BadRequest(new { message = "EndsOn must be after StartsOn." });
        }

        var offering = await _dbContext.CourseOfferings
            .FirstOrDefaultAsync(o => o.CourseOfferingId == offeringId && o.CourseId == id);
        if (offering is null)
        {
            return NotFound(new { message = "Course offering not found." });
        }

        var duplicateExists = await _dbContext.CourseOfferings
            .AnyAsync(o =>
                o.CourseOfferingId != offeringId &&
                o.CourseId == id &&
                o.Term == term &&
                o.Year == request.Year);
        if (duplicateExists)
        {
            return BadRequest(new { message = "Another offering already exists for this course, term, and year." });
        }

        offering.Term = term;
        offering.Year = request.Year;
        offering.Capacity = request.Capacity;
        offering.StartsOn = request.StartsOn;
        offering.EndsOn = request.EndsOn;
        offering.IsEnrollmentOpen = request.IsEnrollmentOpen;

        await _dbContext.SaveChangesAsync();

        var dto = await GetOfferingSummaryDtoAsync(offering.CourseOfferingId);
        if (dto is null)
        {
            return StatusCode(500, new { message = "Failed to load updated offering." });
        }

        return Ok(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}/offerings/{offeringId:int}")]
    public async Task<IActionResult> DeleteOffering(int id, int offeringId)
    {
        var offering = await _dbContext.CourseOfferings
            .FirstOrDefaultAsync(o => o.CourseOfferingId == offeringId && o.CourseId == id);

        if (offering is null)
        {
            return NotFound(new { message = "Course offering not found." });
        }

        _dbContext.CourseOfferings.Remove(offering);
        await _dbContext.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{id:int}/enrollments")]
    public async Task<ActionResult<CourseEnrollmentDetailsDto>> GetCourseEnrollments(
        int id,
        [FromQuery] int? courseOfferingId,
        [FromQuery] string status = "active")
    {
        await _enrollmentLifecycleService.MarkCompletedEnrollmentsAsync();

        var course = await _dbContext.Courses
            .Include(c => c.Offerings)
            .ThenInclude(o => o.Enrollments)
            .FirstOrDefaultAsync(c => c.CourseId == id);

        if (course is null)
        {
            return NotFound(new { message = "Course not found." });
        }

        var offerings = ToOfferingSummaryDtos(course.Offerings);
        int? selectedOfferingId = courseOfferingId;

        if (!selectedOfferingId.HasValue && offerings.Count > 0)
        {
            selectedOfferingId = offerings
                .OrderByDescending(o => o.Year)
                .ThenByDescending(o => o.StartsOn)
                .Select(o => (int?)o.CourseOfferingId)
                .FirstOrDefault();
        }

        if (selectedOfferingId.HasValue && !offerings.Any(o => o.CourseOfferingId == selectedOfferingId.Value))
        {
            return NotFound(new { message = "Course offering not found for this course." });
        }

        var normalizedStatus = NormalizeStatus(status);
        if (normalizedStatus is null)
        {
            return BadRequest(new { message = "Invalid status filter. Allowed values: active, completed, all." });
        }

        var enrollmentsQuery = _dbContext.Enrollments
            .Include(e => e.User)
            .Include(e => e.CourseOffering)
            .Where(e => e.CourseOffering != null && e.CourseOffering.CourseId == id);

        if (selectedOfferingId.HasValue)
        {
            enrollmentsQuery = enrollmentsQuery.Where(e => e.CourseOfferingId == selectedOfferingId.Value);
        }

        if (normalizedStatus != "all")
        {
            var statusEnum = normalizedStatus == "active" ? EnrollmentStatus.Active : EnrollmentStatus.Completed;
            enrollmentsQuery = enrollmentsQuery.Where(e => e.Status == statusEnum);
        }

        var students = await enrollmentsQuery
            .OrderByDescending(e => e.EnrolledAt)
            .Select(e => new EnrolledStudentDto
            {
                UserId = e.UserId,
                Email = e.User != null ? (e.User.Email ?? string.Empty) : string.Empty,
                EnrolledAt = e.EnrolledAt,
                Status = e.Status.ToString(),
                CompletedAt = e.CompletedAt
            })
            .ToListAsync();

        var response = new CourseEnrollmentDetailsDto
        {
            CourseId = course.CourseId,
            Title = course.Title,
            Description = course.Description,
            CreatedAt = course.CreatedAt,
            CourseOfferingId = selectedOfferingId,
            StatusFilter = normalizedStatus,
            Offerings = offerings,
            Students = students
        };

        return Ok(response);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<CourseReadDto>> CreateCourse([FromBody] CourseCreateDto request)
    {
        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(new { message = "Invalid user token." });
        }

        var course = new Course
        {
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = userId
        };

        _dbContext.Courses.Add(course);
        await _dbContext.SaveChangesAsync();

        var response = ToReadDto(course, new List<CourseOfferingSummaryDto>());
        return CreatedAtAction(nameof(GetCourseById), new { id = course.CourseId }, response);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCourse(int id, [FromBody] CourseUpdateDto request)
    {
        var course = await _dbContext.Courses.FirstOrDefaultAsync(c => c.CourseId == id);
        if (course is null)
        {
            return NotFound(new { message = "Course not found." });
        }

        course.Title = request.Title.Trim();
        course.Description = request.Description.Trim();

        await _dbContext.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _dbContext.Courses.FirstOrDefaultAsync(c => c.CourseId == id);
        if (course is null)
        {
            return NotFound(new { message = "Course not found." });
        }

        _dbContext.Courses.Remove(course);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
    }

    private static CourseReadDto ToReadDto(Course course)
    {
        return ToReadDto(course, ToOfferingSummaryDtos(course.Offerings));
    }

    private static CourseReadDto ToReadDto(Course course, List<CourseOfferingSummaryDto> offerings)
    {
        return new CourseReadDto
        {
            CourseId = course.CourseId,
            Title = course.Title,
            Description = course.Description,
            CreatedAt = course.CreatedAt,
            Offerings = offerings
        };
    }

    private static List<CourseOfferingSummaryDto> ToOfferingSummaryDtos(IEnumerable<CourseOffering> offerings)
    {
        return offerings
            .OrderByDescending(o => o.Year)
            .ThenByDescending(o => o.StartsOn)
            .Select(o =>
            {
                var activeEnrollmentCount = o.Enrollments.Count(e => e.Status == EnrollmentStatus.Active);
                return new CourseOfferingSummaryDto
                {
                    CourseOfferingId = o.CourseOfferingId,
                    Term = o.Term.ToString(),
                    Year = o.Year,
                    Capacity = o.Capacity,
                    ActiveEnrollmentCount = activeEnrollmentCount,
                    SeatsLeft = Math.Max(0, o.Capacity - activeEnrollmentCount),
                    StartsOn = o.StartsOn,
                    EndsOn = o.EndsOn,
                    IsEnrollmentOpen = o.IsEnrollmentOpen
                };
            })
            .ToList();
    }

    private async Task<CourseOfferingSummaryDto?> GetOfferingSummaryDtoAsync(int offeringId)
    {
        var offering = await _dbContext.CourseOfferings
            .Include(o => o.Enrollments)
            .FirstOrDefaultAsync(o => o.CourseOfferingId == offeringId);

        if (offering is null)
        {
            return null;
        }

        var activeEnrollmentCount = offering.Enrollments.Count(e => e.Status == EnrollmentStatus.Active);
        return new CourseOfferingSummaryDto
        {
            CourseOfferingId = offering.CourseOfferingId,
            Term = offering.Term.ToString(),
            Year = offering.Year,
            Capacity = offering.Capacity,
            ActiveEnrollmentCount = activeEnrollmentCount,
            SeatsLeft = Math.Max(0, offering.Capacity - activeEnrollmentCount),
            StartsOn = offering.StartsOn,
            EndsOn = offering.EndsOn,
            IsEnrollmentOpen = offering.IsEnrollmentOpen
        };
    }

    private static bool TryParseTerm(string term, out TermType termValue)
    {
        return Enum.TryParse(term, true, out termValue);
    }

    private static string? NormalizeStatus(string status)
    {
        var normalized = status.Trim().ToLowerInvariant();
        return normalized is "active" or "completed" or "all" ? normalized : null;
    }
}
