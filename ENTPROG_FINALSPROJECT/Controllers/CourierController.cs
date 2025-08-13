using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using AniLink.Data;
using AniLink.Models;

namespace AniLink.Controllers
{
    [Authorize(Roles = "Courier")]
    public class CourierController : Controller
    {
        private readonly AppDbContext _context;

        public CourierController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Courier
        public async Task<IActionResult> Index()
        {
            var couriers = await _context.Couriers.ToListAsync();
            return View(couriers);
        }

        // GET: Courier/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var courier = await _context.Couriers
                .FirstOrDefaultAsync(m => m.CourierID == id);

            if (courier == null) return NotFound();

            return View(courier);
        }

        // GET: Courier/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Courier/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CourierID,CourierName,ContactNumber,Email,VehicleType,Status")] Courier courier)
        {
            if (!ModelState.IsValid) return View(courier);

            _context.Add(courier);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Courier/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var courier = await _context.Couriers.FindAsync(id);
            if (courier == null) return NotFound();

            return View(courier);
        }

        // POST: Courier/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CourierID,CourierName,ContactNumber,Email,VehicleType,Status")] Courier courier)
        {
            if (id != courier.CourierID) return NotFound();
            if (!ModelState.IsValid) return View(courier);

            try
            {
                _context.Update(courier);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourierExists(courier.CourierID))
                    return NotFound();
                else
                    throw;
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Courier/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var courier = await _context.Couriers
                .FirstOrDefaultAsync(m => m.CourierID == id);

            if (courier == null) return NotFound();

            return View(courier);
        }

        // POST: Courier/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var courier = await _context.Couriers.FindAsync(id);
            if (courier != null)
            {
                _context.Couriers.Remove(courier);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Courier/Dashboard
        public IActionResult Dashboard()
        {
            return View();
        }

        private bool CourierExists(int id)
        {
            return _context.Couriers.Any(e => e.CourierID == id);
        }
    }
}
