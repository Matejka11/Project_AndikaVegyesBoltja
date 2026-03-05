using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Projectmunka.Models // <--- EZT ELLENŐRIZD! Pontosan ez legyen!
{
    public class Category // <--- A 'public' kulcsszó kötelező!
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public string Name { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}