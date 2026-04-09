using System.ComponentModel.DataAnnotations;

namespace InternetShop.ViewModels
{
    public class ContactViewModel
    {
        [Required(ErrorMessage = "Введите имя")]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Message { get; set; }
    }
}