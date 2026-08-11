using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models.Enums;

public enum ProjectStatus
{
    [Display(Name = "In progress")]
    InProgress = 1,

    [Display(Name = "Completed")]
    Completed = 2,

    [Display(Name = "Maintained")]
    Maintained = 3,

    [Display(Name = "Archived")]
    Archived = 4
}
