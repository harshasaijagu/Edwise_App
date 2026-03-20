namespace EdWise.Api.Domain.Entities;

public class Enrollment
{
    public int EnrollmentId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int CourseOfferingId { get; set; }
    public DateTime EnrolledAt { get; set; }
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Active;
    public DateTime? CompletedAt { get; set; }

    public ApplicationUser? User { get; set; }
    public CourseOffering? CourseOffering { get; set; }
}
