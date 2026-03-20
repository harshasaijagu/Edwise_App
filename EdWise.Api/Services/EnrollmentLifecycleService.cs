using EdWise.Api.Data;
using EdWise.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EdWise.Api.Services;

public class EnrollmentLifecycleService
{
    private readonly AppDbContext _dbContext;

    public EnrollmentLifecycleService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> MarkCompletedEnrollmentsAsync()
    {
        var now = DateTime.UtcNow;

        var enrollments = await _dbContext.Enrollments
            .Include(e => e.CourseOffering)
            .Where(e =>
                e.Status == EnrollmentStatus.Active &&
                e.CourseOffering != null &&
                e.CourseOffering.EndsOn < now)
            .ToListAsync();

        if (enrollments.Count == 0)
        {
            return 0;
        }

        foreach (var enrollment in enrollments)
        {
            enrollment.Status = EnrollmentStatus.Completed;
            enrollment.CompletedAt ??= now;
        }

        await _dbContext.SaveChangesAsync();
        return enrollments.Count;
    }
}
