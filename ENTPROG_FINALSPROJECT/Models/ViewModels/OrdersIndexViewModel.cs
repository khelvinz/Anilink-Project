using AniLink.Models;
using System.Collections.Generic;

namespace AniLink.ViewModels
{
    public class OrdersIndexViewModel
    {
        public List<OrderVM> Orders { get; set; } = new List<OrderVM>();  // change here
        public List<CartItem> Cart { get; set; } = new List<CartItem>();
        public OrdersTB CheckoutOrder { get; set; }
    }

    // CartItem class example (put this somewhere accessible)
    public class CartItem
    {
        public int ProductID { get; set; }
        public int QuantityOrdered { get; set; }
        public decimal TotalAmount { get; set; }
        // can add more fields if needed
    }
}
