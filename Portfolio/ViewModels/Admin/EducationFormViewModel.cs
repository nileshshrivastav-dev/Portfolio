using System.ComponentModel.DataAnnotations;
using Portfolio.Models.Entities;

namespace Portfolio.ViewModels.Admin;

public class EducationFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter the institution name.")]
    [StringLength(180)]
    [Display(Name = "Institution")]
    public string Institution { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter the degree.")]
    [StringLength(150)]
    [Display(Name = "Degree")]
    public string Degree { get; set; } = string.Empty;

    [StringLength(150)]
    [Display(Name = "Field of study")]
    public string? FieldOfStudy { get; set; }

    [StringLength(160)]
    [Display(Name = "Location")]
    public string? Location { get; set; }

    [Required(ErrorMessage = "Please enter a start date.")]
    [DataType(DataType.Date)]
    [Display(Name = "Start date")]
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [DataType(DataType.Date)]
    [Display(Name = "End date")]
    public DateOnly? EndDate { get; set; }

    [StringLength(60)]
    [Display(Name = "Grade", Description = "e.g. 8.4 / 10 CGPA or First Class.")]
    public string? Grade { get; set; }

    [StringLength(2000)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    public bool IsEdit => Id > 0;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate is not null && EndDate < StartDate)
        {
            yield return new ValidationResult(
                "The end date cannot be before the start date.",
                new[] { nameof(EndDate) });
        }
    }

    public static EducationFormViewModel FromEntity(Education entity) => new()
    {
        Id = entity.Id,
        Institution = entity.Institution,
        Degree = entity.Degree,
        FieldOfStudy = entity.FieldOfStudy,
        Location = entity.Location,
        StartDate = entity.StartDate,
        EndDate = entity.EndDate,
        Grade = entity.Grade,
        Description = entity.Description,
        DisplayOrder = entity.DisplayOrder
    };

    public Education ToEntity() => ApplyTo(new Education());

    public Education ApplyTo(Education entity)
    {
        entity.Institution = Institution.Trim();
        entity.Degree = Degree.Trim();
        entity.FieldOfStudy = FieldOfStudy?.Trim();
        entity.Location = Location?.Trim();
        entity.StartDate = StartDate;
        entity.EndDate = EndDate;
        entity.Grade = Grade?.Trim();
        entity.Description = Description?.Trim();
        entity.DisplayOrder = DisplayOrder;
        return entity;
    }
}
