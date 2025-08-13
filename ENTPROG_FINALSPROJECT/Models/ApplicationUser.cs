using Microsoft.AspNetCore.Identity;

namespace AniLink.Models
{
    public class ApplicationUser : IdentityUser
    {
      
        public int? FarmerID { get; set; }
        public int? BuyerID { get; set; }
        public int? CourierID { get; set; }
    }
}
