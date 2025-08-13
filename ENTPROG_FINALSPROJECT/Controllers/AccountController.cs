using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AniLink.Models;
using AniLink.ViewModels;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using AniLink.Data;  // For AppDbContext
using System.Linq;
using System.Security.Claims;

namespace AniLink.Controllers
{
    //[AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _context;  // Add this

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext context)  // Inject it here
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (model.Role == "Buyer" && string.IsNullOrWhiteSpace(model.Address))
            {
                ModelState.AddModelError("Address", "The Address field is required for Buyers.");
            }

            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Ensure role exists
                if (!await _roleManager.RoleExistsAsync(model.Role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(model.Role));
                }

                // Add user to role
                await _userManager.AddToRoleAsync(user, model.Role);

                // Create role-specific entity and link IDs
                if (model.Role == "Farmer")
                {
                    var farmer = new FarmersTB
                    {
                        Name = model.Name,
                        Location = model.Location,
                        Contact = model.Contact,
                        ApplicationUserId = user.Id,
                        DateCreated = DateTime.Now
                    };
                    _context.Farmers.Add(farmer);
                    await _context.SaveChangesAsync();

                    // Update ApplicationUser with FarmerID
                    user.FarmerID = farmer.FarmerID;
                }
                else if (model.Role == "Buyer")
                {
                    var buyer = new BuyersTB
                    {
                        Name = model.Name,
                        Contact = model.Contact,
                        Address = model.Address,
                        ApplicationUserId = user.Id,
                        DateCreated = DateTime.Now
                    };
                    _context.Buyers.Add(buyer);
                    await _context.SaveChangesAsync();

                    // Update ApplicationUser with BuyerID
                    user.BuyerID = buyer.BuyerID;
                }
                else if (model.Role == "Courier")
                {
                    var courier = new Courier
                    {
                        Name = model.Name,
                        ContactNumber = model.Contact,
                        ApplicationUserId = user.Id,
                        DateCreated = DateTime.Now
                    };
                    _context.Couriers.Add(courier);
                    await _context.SaveChangesAsync();

                    // Update ApplicationUser with CourierID
                    user.CourierID = courier.CourierID;
                }

                // Save the ID updates to ApplicationUser
                await _userManager.UpdateAsync(user);

                // Add role-specific claims
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Role, model.Role)
        };

                if (user.FarmerID.HasValue)
                    claims.Add(new Claim("FarmerID", user.FarmerID.Value.ToString()));
                if (user.BuyerID.HasValue)
                    claims.Add(new Claim("BuyerID", user.BuyerID.Value.ToString()));
                if (user.CourierID.HasValue)
                    claims.Add(new Claim("CourierID", user.CourierID.Value.ToString()));

                await _userManager.AddClaimsAsync(user, claims);

                await _signInManager.SignInAsync(user, isPersistent: false);

                return RedirectToAction("Dashboard", model.Role + "s");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                var roles = await _userManager.GetRolesAsync(user);
                var claims = await _userManager.GetClaimsAsync(user);

                // You can now access these anywhere via:
                // User.FindFirstValue("FarmerID") etc.

                return RedirectToAction("Dashboard", roles[0] + "s");
            }

            ModelState.AddModelError("", "Invalid login attempt");
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied() => View();
    }
}
