using System.ComponentModel.DataAnnotations;

namespace Infoeduka.Web.ViewModels;

public class ChangeTemporaryPasswordViewModel
{
    [Required(ErrorMessage = "Unesite e-mail adresu.")]
    [EmailAddress(ErrorMessage = "Unesite ispravnu e-mail adresu.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Unesite privremenu lozinku.")]
    [DataType(DataType.Password)]
    [Display(Name = "Privremena lozinka")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Unesite novu lozinku.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nova lozinka")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ponovite novu lozinku.")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Nove lozinke se ne podudaraju.")]
    [Display(Name = "Potvrda nove lozinke")]
    public string ConfirmPassword { get; set; } = string.Empty;
}