using System.ComponentModel.DataAnnotations;

namespace MyBlazorApp.Models
{
    public class SetPinDto
    {
         [Required]
        [StringLength(6, MinimumLength = 4, ErrorMessage = "PIN ต้องมี 4-6 หลัก")]
        public string Pin { get; set; } = string.Empty;
    }
}