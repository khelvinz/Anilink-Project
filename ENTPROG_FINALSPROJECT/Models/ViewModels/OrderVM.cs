namespace AniLink.Models 
{
    public class OrderVM
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }  // e.g., "Pending", "Shipped"
        public decimal TotalAmount { get; set; }
        public string ProductName { get; set; } // Added
        public string BuyerName { get; set; }
        public string FarmerName { get; set; }
        public int QuantityOrdered { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string CourierName { get; set; }
        public string DeliveryAddress { get; set; }
        public string PaymentMethod { get; set; }
    }
}