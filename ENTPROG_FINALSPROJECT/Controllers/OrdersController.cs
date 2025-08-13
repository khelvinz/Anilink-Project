using AniLink.Data;
using AniLink.Models;
using AniLink.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AniLink.Controllers
{
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;
        private const string SessionCartKey = "Cart";

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.Buyer)
                .Include(o => o.Product)
                .Include(o => o.Farmer)
                .Include(o => o.Courier)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var viewModel = new OrdersIndexViewModel
            {
                Orders = orders.Select(o => new OrderVM
                {
                    OrderId = o.OrderID,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    TotalAmount = o.TotalAmount,
                    ProductName = o.Product?.Variety ?? "N/A",
                    BuyerName = o.Buyer?.Name ?? "N/A",
                    FarmerName = o.Farmer?.Name ?? "N/A",
                    CourierName = o.Courier?.Name ?? "N/A",
                    QuantityOrdered = o.QuantityOrdered,
                    DeliveryDate = o.DeliveryDate,
                    DeliveryAddress = o.DeliveryAddress,
                    PaymentMethod = o.PaymentMethod
                }).ToList(),
                Cart = GetCartFromSession(),
                CheckoutOrder = null
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Buyer)
                .Include(o => o.Product)
                .Include(o => o.Farmer)
                .Include(o => o.Courier)
                .FirstOrDefaultAsync(m => m.OrderID == id);

            return order == null ? NotFound() : View(order);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            return order == null ? NotFound() : View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OrdersTB order)
        {
            if (id != order.OrderID) return NotFound();

            if (!ModelState.IsValid) return View(order);

            try
            {
                _context.Update(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                return OrdersTBExists(order.OrderID) ? RedirectToAction(nameof(Index)) : NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Buyer)
                .Include(o => o.Product)
                .Include(o => o.Farmer)
                .FirstOrDefaultAsync(m => m.OrderID == id);

            return order == null ? NotFound() : View(order);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity)
        {
            if (quantity <= 0) return BadRequest("Quantity must be positive");

            var product = _context.Products.Find(productId);
            if (product == null) return NotFound("Product not found");

            var cart = GetCartFromSession();
            var cartItem = cart.FirstOrDefault(c => c.ProductID == productId);

            if (cartItem != null)
            {
                cartItem.QuantityOrdered += quantity;
                cartItem.TotalAmount = cartItem.QuantityOrdered * product.Price;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductID = productId,
                    QuantityOrdered = quantity,
                    TotalAmount = quantity * product.Price
                });
            }

            SaveCartToSession(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = GetCartFromSession();
            cart.RemoveAll(c => c.ProductID == productId);
            SaveCartToSession(cart);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(OrdersTB checkoutOrder)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", new OrdersIndexViewModel
                {
                    Cart = GetCartFromSession(),
                    CheckoutOrder = checkoutOrder
                });
            }

            var cart = GetCartFromSession();
            if (!cart.Any())
            {
                TempData["Error"] = "Your cart is empty";
                return RedirectToAction(nameof(Index));
            }

            foreach (var item in cart)
            {
                _context.Orders.Add(new OrdersTB
                {
                    BuyerID = checkoutOrder.BuyerID,
                    ProductID = item.ProductID,
                    FarmerID = await _context.Products
                        .Where(p => p.ProductID == item.ProductID)
                        .Select(p => p.FarmerID)
                        .FirstOrDefaultAsync(),
                    QuantityOrdered = item.QuantityOrdered,
                    TotalAmount = item.TotalAmount,
                    OrderDate = DateTime.Now,
                    Status = "Pending",
                    DeliveryAddress = checkoutOrder.DeliveryAddress,
                    PaymentMethod = checkoutOrder.PaymentMethod
                });
            }

            await _context.SaveChangesAsync();
            ClearCart();

            TempData["Success"] = "Order placed successfully!";
            return RedirectToAction(nameof(Index));
        }

        private bool OrdersTBExists(int id) => _context.Orders.Any(e => e.OrderID == id);

        private List<CartItem> GetCartFromSession()
        {
            var cartJson = HttpContext.Session.GetString(SessionCartKey);
            return string.IsNullOrEmpty(cartJson)
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(cartJson);
        }

        private void SaveCartToSession(List<CartItem> cart) =>
            HttpContext.Session.SetString(SessionCartKey, JsonConvert.SerializeObject(cart));

        private void ClearCart() => HttpContext.Session.Remove(SessionCartKey);
    }
}