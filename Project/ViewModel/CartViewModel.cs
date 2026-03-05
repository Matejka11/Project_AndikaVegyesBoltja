using System.Collections.Generic;
using System.Linq;
using Projectmunka.Models;

namespace Projectmunka.ViewModels
{
    public class CartViewModel
    {
        public Cart Cart { get; set; }
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal TotalAmount { get; set; }
        public int TotalItems { get; set; }
    }
}