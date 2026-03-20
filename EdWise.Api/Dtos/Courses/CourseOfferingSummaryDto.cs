namespace EdWise.Api.Dtos.Courses;

public class CourseOfferingSummaryDto
{
    public int CourseOfferingId { get; set; }
    public string Term { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Capacity { get; set; }
    public int ActiveEnrollmentCount { get; set; }
    public int SeatsLeft { get; set; }
    public DateTime StartsOn { get; set; }
    public DateTime EndsOn { get; set; }
    public bool IsEnrollmentOpen { get; set; }
}
