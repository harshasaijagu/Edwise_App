using EdWise.Api.Data;
using EdWise.Api.Domain.Entities;
using EdWise.Api.Dtos.Enrollments;
using EdWise.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace EdWise.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly EnrollmentLifecycleService _enrollmentLifecycleService;

    public EnrollmentsController(AppDbContext dbContext, EnrollmentLifecycleService enrollmentLifecycleService)
    {
        _dbContext = dbContext;
        _enrollmentLifecycleService = enrollmentLifecycleService;
    }

    [Authorize(Roles = "Student")]
    [HttpPost]
    public async Task<ActionResult<EnrollmentReadDto>> Enroll([FromBody] EnrollmentCreateDto request)
    {
        await _enrollmentLifecycleService.MarkCompletedEnrollmentsAsync();

        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(new { message = "Invalid user token." });
        }

        var offering = await _dbContext.CourseOfferings
            .FirstOrDefaultAsync(o => o.CourseOfferingId == request.CourseOfferingId);
        if (offering is null)
        {
            return NotFound(new { message = "Course offering not found." });
        }

        if (offering.EndsOn <= DateTime.UtcNow)
        {
            return BadRequest(new { message = "This offering has already ended." });
        }

        if (!offering.IsEnrollmentOpen)
        {
            return BadRequest(new { message = "Enrollment is closed for this offering." });
        }

        var alreadyEnrolled = await _dbContext.Enrollments
            .AnyAsync(e => e.UserId == userId && e.CourseOfferingId == request.CourseOfferingId);
        if (alreadyEnrolled)
        {
            return BadRequest(new { message = "You are already enrolled in this offering." });
        }

        var activeEnrollmentCount = await _dbContext.Enrollments
            .CountAsync(e => e.CourseOfferingId == request.CourseOfferingId && e.Status == EnrollmentStatus.Active);
        if (activeEnrollmentCount >= offering.Capacity)
        {
            return Conflict(new { message = "Class is full." });
        }

        var enrollment = new Enrollment
        {
            UserId = userId,
            CourseOfferingId = request.CourseOfferingId,
            EnrolledAt = DateTime.UtcNow,
            Status = EnrollmentStatus.Active
        };

        _dbContext.Enrollments.Add(enrollment);
        await _dbContext.SaveChangesAsync();

        return Ok(new EnrollmentReadDto
        {
            EnrollmentId = enrollment.EnrollmentId,
            CourseOfferingId = enrollment.CourseOfferingId,
            EnrolledAt = enrollment.EnrolledAt,
            Status = enrollment.Status.ToString()
        });
    }

    [Authorize(Roles = "Student")]
    [HttpDelete("{courseOfferingId:int}")]
    public async Task<IActionResult> Unenroll(int courseOfferingId)
    {
        await _enrollmentLifecycleService.MarkCompletedEnrollmentsAsync();

        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(new { message = "Invalid user token." });
        }

        var enrollment = await _dbContext.Enrollments
            .FirstOrDefaultAsync(e =>
                e.UserId == userId &&
                e.CourseOfferingId == courseOfferingId &&
                e.Status == EnrollmentStatus.Active);

        if (enrollment is null)
        {
            return NotFound(new { message = "Active enrollment not found for this offering." });
        }

        enrollment.Status = EnrollmentStatus.Dropped;
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "Student")]
    [HttpGet("my-courses")]
    public async Task<ActionResult<IEnumerable<MyCourseDto>>> GetMyCourses([FromQuery] string status = "active")
    {
        await _enrollmentLifecycleService.MarkCompletedEnrollmentsAsync();

        var userId = GetCurrentUserId();
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized(new { message = "Invalid user token." });
        }

        var normalizedStatus = NormalizeStatus(status);
        if (normalizedStatus is null)
        {
            return BadRequest(new { message = "Invalid status filter. Allowed values: active, completed, all." });
        }

        var courses = await _dbContext.Enrollments
            .Include(e => e.CourseOffering!)
            .ThenInclude(o => o.Course)
            .Where(e => e.UserId == userId && e.CourseOffering != null && e.CourseOffering.Course != null)
            .Where(e =>
                normalizedStatus == "all" ||
                (normalizedStatus == "active" && e.Status == EnrollmentStatus.Active) ||
                (normalizedStatus == "completed" && e.Status == EnrollmentStatus.Completed))
            .OrderByDescending(e => e.CourseOffering!.Year)
            .ThenByDescending(e => e.CourseOffering!.StartsOn)
            .Select(e => new MyCourseDto
            {
                EnrollmentId = e.EnrollmentId,
                CourseId = e.CourseOffering!.Course!.CourseId,
                CourseOfferingId = e.CourseOfferingId,
                Title = e.CourseOffering.Course.Title,
                Description = e.CourseOffering.Course.Description,
                CreatedAt = e.CourseOffering.Course.CreatedAt,
                Term = e.CourseOffering.Term.ToString(),
                Year = e.CourseOffering.Year,
                StartsOn = e.CourseOffering.StartsOn,
                EndsOn = e.CourseOffering.EndsOn,
                EnrolledAt = e.EnrolledAt,
                Status = e.Status.ToString(),
                CompletedAt = e.CompletedAt
            })
            .ToListAsync();

        return Ok(courses);
    }

    private string? GetCurrentUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
    }

    private static string? NormalizeStatus(string status)
    {
        var normalized = status.Trim().ToLowerInvariant();
        return normalized is "active" or "completed" or "all" ? normalized : null;
    }
}
