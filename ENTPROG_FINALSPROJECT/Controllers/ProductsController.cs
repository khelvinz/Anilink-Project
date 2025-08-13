using AniLink.Data;
using AniLink.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AniLink.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(AppDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Products
        public async Task<IActionResult> Index(string searchString)
        {
            try
            {
                var farmerId = GetCurrentFarmerId();
                var query = _context.Products
                    .Include(p => p.Farmer)
                    .Where(p => p.FarmerID == farmerId);

                if (!string.IsNullOrEmpty(searchString))
                {
                    query = query.Where(p =>
                        p.Variety.Contains(searchString) ||
                        p.Description.Contains(searchString));
                }

                return View(await query.ToListAsync());
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "User is not a registered farmer");
                TempData["Error"] = "You must be registered as a farmer to manage products.";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            try
            {
                return View(new ProductsINV { FarmerID = GetCurrentFarmerId() });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Non-farmer attempted product creation");
                TempData["Error"] = "Only registered farmers can create products.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductsINV product)
        {
            try
            {
                product.FarmerID = GetCurrentFarmerId();

                if (ModelState.IsValid)
                {
                    _context.Add(product);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"{product.Variety} added successfully!";
                    return RedirectToAction(nameof(Index));
                }
                return View(product);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Non-farmer attempted product creation");
                TempData["Error"] = "Only registered farmers can create products.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var product = await _context.Products.FindAsync(id);
                if (product == null) return NotFound();

                if (product.FarmerID != GetCurrentFarmerId())
                    return Forbid();

                return View(product);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Non-farmer attempted product edit");
                TempData["Error"] = "Only product owners can edit products.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductsINV product)
        {
            try
            {
                if (id != product.ProductID) return NotFound();

                if (product.FarmerID != GetCurrentFarmerId())
                    return Forbid();

                if (ModelState.IsValid)
                {
                    try
                    {
                        _context.Update(product);
                        await _context.SaveChangesAsync();
                        TempData["Success"] = "Product updated successfully!";
                    }
                    catch (DbUpdateConcurrencyException)
                    {
                        if (!ProductExists(product.ProductID))
                            return NotFound();
                        throw;
                    }
                    return RedirectToAction(nameof(Index));
                }
                return View(product);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Non-farmer attempted product edit");
                TempData["Error"] = "Only product owners can edit products.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            try
            {
                if (id == null) return NotFound();

                var product = await _context.Products
                    .Include(p => p.Farmer)
                    .FirstOrDefaultAsync(m => m.ProductID == id);

                if (product == null) return NotFound();
                if (product.FarmerID != GetCurrentFarmerId())
                    return Forbid();

                return View(product);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Non-farmer attempted product deletion");
                TempData["Error"] = "Only product owners can delete products.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null) return NotFound();

                if (product.FarmerID != GetCurrentFarmerId())
                    return Forbid();

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Product deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Non-farmer attempted product deletion");
                TempData["Error"] = "Only product owners can delete products.";
                return RedirectToAction(nameof(Index));
            }
        }

        private bool ProductExists(int id) =>
            _context.Products.Any(e => e.ProductID == id);

        private int GetCurrentFarmerId()
        {
            var farmerIdClaim = User.FindFirstValue("FarmerID");

            if (string.IsNullOrEmpty(farmerIdClaim))
            {
                _logger.LogWarning($"Missing FarmerID claim for user: {User.Identity?.Name}");
                throw new InvalidOperationException("User is not registered as a farmer.");
            }

            if (!int.TryParse(farmerIdClaim, out var farmerId))
            {
                _logger.LogError($"Invalid FarmerID format for user: {User.Identity?.Name}");
                throw new InvalidOperationException("Invalid farmer account configuration.");
            }

            return farmerId;
        }
    }
}