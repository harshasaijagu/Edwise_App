namespace EdWise.Api.Dtos.Enrollments;

public class MyCourseDto
{
    public int EnrollmentId { get; set; }
    public int CourseId { get; set; }
    public int CourseOfferingId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Term { get; set; } = string.Empty;
    public int Year { get; set; }
    public DateTime StartsOn { get; set; }
    public DateTime EndsOn { get; set; }
    public DateTime EnrolledAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? CompletedAt { get; set; }
}
