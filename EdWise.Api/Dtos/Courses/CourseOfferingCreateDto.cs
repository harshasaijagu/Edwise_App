using System.ComponentModel.DataAnnotations;

namespace EdWise.Api.Dtos.Courses;

public class CourseOfferingCreateDto
{
    [Required]
    [RegularExpression("Spring|Summer|Fall", ErrorMessage = "Term must be Spring, Summer, or Fall.")]
    public string Term { get; set; } = string.Empty;

    [Range(2000, 2100)]
    public int Year { get; set; }

    [Range(1, 10000)]
    public int Capacity { get; set; }

    public DateTime StartsOn { get; set; }
    public DateTime EndsOn { get; set; }

    public bool IsEnrollmentOpen { get; set; } = true;
}
