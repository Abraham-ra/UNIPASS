using System.ComponentModel.DataAnnotations;

namespace UNIPASS.Models
{
    public class LoginViewModel
    {
        [Required]
        [RegularExpression(@"^\d{8}-\d{2}$",
            ErrorMessage = "Formato: 22721810-05")]
        public string Matricula { get; set; }

        [Required]
        [MinLength(4)]
        public string Password { get; set; }
    }
}