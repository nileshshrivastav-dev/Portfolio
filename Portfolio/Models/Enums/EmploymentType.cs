using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.Enums;

public enum EmploymentType
{
    [Display(Name = "Full-time")]
    FullTime = 1,

    [Display(Name = "Part-time")]
    PartTime = 2,

    [Display(Name = "Contract")]
    Contract = 3,

    [Display(Name = "Freelance")]
    Freelance = 4,

    [Display(Name = "Internship")]
    Internship = 5,

    [Display(Name = "Self-employed")]
    SelfEmployed = 6
}
