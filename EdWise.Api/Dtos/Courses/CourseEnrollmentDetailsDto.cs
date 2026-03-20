namespace EdWise.Api.Dtos.Courses;

public class CourseEnrollmentDetailsDto
{
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int? CourseOfferingId { get; set; }
    public string? StatusFilter { get; set; }
    public List<CourseOfferingSummaryDto> Offerings { get; set; } = new();
    public List<EnrolledStudentDto> Students { get; set; } = new();
}
