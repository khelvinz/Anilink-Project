using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AniLink.Models
{
    public class ProductsINV
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductID { get; set; }

        [ForeignKey("Farmer")]
        public int FarmerID { get; set; }

        [Required]
        [StringLength(255)]
        public string Variety { get; set; }

        [Required]
        public int Quantity { get; set; }

        [StringLength(500)] 
        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public DateTime DateAdded { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual FarmersTB Farmer { get; set; }
        public virtual ICollection<OrdersTB> Orders { get; set; }
    }
}