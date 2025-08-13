using AniLink.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AniLink.Services
{
    public interface IOrderService
    {
        Task<OrderResult> PlaceOrder(int buyerId,
                                   Dictionary<int, int> cartItems,
                                   string deliveryAddress,
                                   string paymentMethod);

        Task<bool> CancelOrder(int orderId);
        Task<List<OrderVM>> GetBuyerOrders(int buyerId);
        Task<OrderDetailsVM> GetOrderDetails(int orderId);
    }

    // Supporting classes
    public class OrderResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int OrderId { get; set; }
    }
}