using System.ComponentModel.DataAnnotations;

namespace Infoeduka.Web.ViewModels
{
    public class CourseCreateViewModel
    {
        [Display(Name = "Naziv")]
        [Required(ErrorMessage = "Naziv kolegija je obvezan.")]
        [StringLength(256, ErrorMessage = "Naziv može imati najviše 256 znakova.")]
        public string Name { get; set; } = string.Empty;
    }
}
