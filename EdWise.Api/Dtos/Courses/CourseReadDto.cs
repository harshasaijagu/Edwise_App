namespace EdWise.Api.Dtos.Courses;

public class CourseReadDto
{
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<CourseOfferingSummaryDto> Offerings { get; set; } = new();
}
