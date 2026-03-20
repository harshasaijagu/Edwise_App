namespace EdWise.Api.Domain.Entities;

public class CourseOffering
{
    public int CourseOfferingId { get; set; }
    public int CourseId { get; set; }
    public TermType Term { get; set; }
    public int Year { get; set; }
    public int Capacity { get; set; }
    public DateTime StartsOn { get; set; }
    public DateTime EndsOn { get; set; }
    public bool IsEnrollmentOpen { get; set; } = true;

    public Course? Course { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
