using AniLink.Data;
using AniLink.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AniLink.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;

        public OrderService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OrderResult> PlaceOrder(int buyerId, Dictionary<int, int> cartItems, string deliveryAddress, string paymentMethod)
        {
            try
            {
                var orders = new List<OrdersTB>();
                decimal totalAmount = 0;

                foreach (var item in cartItems)
                {
                    var product = await _context.Products.FindAsync(item.Key);
                    if (product == null) continue;

                    var order = new OrdersTB
                    {
                        BuyerID = buyerId,
                        ProductID = item.Key,
                        FarmerID = product.FarmerID,
                        QuantityOrdered = item.Value,
                        TotalAmount = product.Price * item.Value,
                        DeliveryAddress = deliveryAddress,
                        PaymentMethod = paymentMethod,
                        Status = "Pending",
                        OrderDate = DateTime.Now
                    };

                    orders.Add(order);
                    totalAmount += order.TotalAmount;
                }

                await _context.Orders.AddRangeAsync(orders);
                await _context.SaveChangesAsync();

                return new OrderResult
                {
                    Success = true,
                    Message = $"Order(s) placed successfully. Total amount: {totalAmount:C}",
                    OrderId = orders.First().OrderID
                };
            }
            catch (Exception ex)
            {
                return new OrderResult
                {
                    Success = false,
                    Message = $"Failed to place order: {ex.Message}"
                };
            }
        }

        public async Task<bool> CancelOrder(int orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            order.Status = "Cancelled";
            order.DeliveryDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<OrderVM>> GetBuyerOrders(int buyerId)
        {
            return await _context.Orders
                .Where(o => o.BuyerID == buyerId)
                .Include(o => o.Product)
                .Select(o => new OrderVM
                {
                    OrderId = o.OrderID,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    TotalAmount = o.TotalAmount,
                    ProductName = o.Product.Variety
                })
                .ToListAsync();
        }

        public async Task<OrderDetailsVM> GetOrderDetails(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.Product)
                .Include(o => o.Farmer)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);

            if (order == null) return null;

            return new OrderDetailsVM
            {
                OrderId = order.OrderID,
                DeliveryAddress = order.DeliveryAddress,
                PaymentMethod = order.PaymentMethod,
                Status = order.Status,
                OrderDate = order.OrderDate,
                Items = new List<OrderItemVM>
                {
                    new OrderItemVM
                    {
                        ProductId = order.ProductID,
                        ProductName = order.Product.Variety,
                        Quantity = order.QuantityOrdered,
                        UnitPrice = order.TotalAmount / order.QuantityOrdered,
                        FarmerName = order.Farmer.Name
                    }
                }
            };
        }
    }
}