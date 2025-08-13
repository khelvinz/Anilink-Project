using AniLink.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;  // Add this
using System.Threading.Tasks;        // Add this

namespace ENTPROG_FINALSPROJECT.Controllers
{
    public class FarmersController : Controller
    {
        private readonly AppDbContext _context;

        public FarmersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Farmers
        public async Task<IActionResult> Index()
        {
            return View(await _context.Farmers.ToListAsync());
        }

        // GET: Farmers/Dashboard
        public IActionResult Dashboard()
        {
            return View();
        }

        // GET: Farmers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var farmer = await _context.Farmers
                .Include(f => f.Products)
                .FirstOrDefaultAsync(m => m.FarmerID == id);

            if (farmer == null) return NotFound();

            return View(farmer);
        }

        // Additional CRUD actions...
    }
}
