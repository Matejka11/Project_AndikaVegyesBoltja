using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Projectmunka.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "A termék neve kötelező")]
        [Display(Name = "Termék neve")]
        public string Name { get; set; } // Név

        [Required(ErrorMessage = "A fajta megadása kötelező")]
        [Display(Name = "Fajta")]
        public string Type { get; set; } // Fajta (pl. Trappista, Kifli)

        [Required(ErrorMessage = "Az ár kötelező")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Ár")]
        public decimal Price { get; set; } // Ár

        [Required(ErrorMessage = "A súly kötelező")]
        [Display(Name = "Súly (kg)")]
        public double Weight { get; set; } // Súly

        [Display(Name = "Kategória")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }

        [Display(Name = "Kép elérési útja")]
        public string ImageUrl { get; set; } = "/images/noimage.png";


    }
}