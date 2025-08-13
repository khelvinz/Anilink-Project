
public class OrderDetailsVM
{
    public int OrderId { get; set; }
    public string DeliveryAddress { get; set; }
    public string PaymentMethod { get; set; }
    public string Status { get; set; } // Added
    public DateTime OrderDate { get; set; } // Added
    public List<OrderItemVM> Items { get; set; } = new();
}

public class OrderItemVM
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string FarmerName { get; set; } // Added
}