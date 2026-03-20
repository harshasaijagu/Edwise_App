using System.ComponentModel.DataAnnotations;

namespace EdWise.Api.Dtos.Enrollments;

public class EnrollmentCreateDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int CourseOfferingId { get; set; }
}
