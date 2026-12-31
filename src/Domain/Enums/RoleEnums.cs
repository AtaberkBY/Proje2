using System.ComponentModel.DataAnnotations;

namespace Domain.Enums;

public enum RoleTypes
{
    [Display(Name = "User")]
    User = 1,

    [Display(Name = "Admin")]
    Admin = 2,
}

