namespace EdWise.Api.Dtos.Enrollments;

public class EnrollmentReadDto
{
    public int EnrollmentId { get; set; }
    public int CourseOfferingId { get; set; }
    public DateTime EnrolledAt { get; set; }
    public string Status { get; set; } = string.Empty;
}
