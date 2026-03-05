using System.ComponentModel.DataAnnotations;

namespace Projectmunka.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Vezetéknév kötelező")]
        [Display(Name = "Vezetéknév")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Keresztnév kötelező")]
        [Display(Name = "Keresztnév")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Email kötelező")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Telefon kötelező")]
        [Phone]
        [Display(Name = "Telefonszám")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Irányítószám kötelező")]
        [Display(Name = "Irányítószám")]
        public string ZipCode { get; set; }

        [Required(ErrorMessage = "Utca, házszám kötelező")]
        [Display(Name = "Utca, házszám")]
        public string Street { get; set; }

        [Required(ErrorMessage = "Jelszó kötelező")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "A két jelszó nem egyezik!")]
        [Display(Name = "Jelszó megerősítése")]
        public string ConfirmPassword { get; set; }
    }

    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email kötelező")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Jelszó kötelező")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Emlékezz rám")]
        public bool RememberMe { get; set; }
    }
}