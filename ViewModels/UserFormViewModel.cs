using System.ComponentModel.DataAnnotations;
using MicroLearnEnglishLMS.Constants;

namespace MicroLearnEnglishLMS.ViewModels;

public class UserFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [StringLength(100, MinimumLength = 6)]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Required]
    [Display(Name = "Role")]
    public string Role { get; set; } = Roles.Student;
}
