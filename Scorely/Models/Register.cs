using System.ComponentModel.DataAnnotations;

namespace Scorely.Models;
public class RegisterModel
{
    [Required]
    [Display(Name = "Display Name")]
    public string DisplayName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = "";

    [Required]
    [Compare(nameof(Password), ErrorMessage = "Passwords don't match")]
    [Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = "";

}
