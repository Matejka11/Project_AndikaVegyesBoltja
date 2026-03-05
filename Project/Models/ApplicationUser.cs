using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Projectmunka.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required, StringLength(100)]
        public string FirstName { get; set; }

        [Required, StringLength(100)]
        public string LastName { get; set; }

        // Új mezők a regisztrációhoz
        [Required]
        public string ZipCode { get; set; } // Irányítószám

        [Required]
        public string Street { get; set; } // Utca, házszám

        // Meglévő mezők (hogy ne legyen hiba a korábbi migrációk miatt)
        public string? City { get; set; }
        public string? Address { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        public virtual Cart Cart { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}