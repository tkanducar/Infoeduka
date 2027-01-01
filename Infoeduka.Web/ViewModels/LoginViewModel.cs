using System.ComponentModel.DataAnnotations;

namespace Infoeduka.Web.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Unesite e-mail adresu.")]
    [EmailAddress(ErrorMessage = "Unesite ispravnu e-mail adresu.")]
    [Display(Name = "E-mail adresa")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Unesite lozinku.")]
    [DataType(DataType.Password)]
    [Display(Name = "Lozinka")]
    public string Password { get; set; } = string.Empty;
}