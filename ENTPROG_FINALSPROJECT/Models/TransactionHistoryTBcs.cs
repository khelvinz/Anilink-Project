using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AniLink.Models
{
    public class TransactionHistoryTB
    {
        [Key]
        public int TransactionID { get; set; }

        [ForeignKey("Order")]
        public int OrderID { get; set; }

        [ForeignKey("Farmer")]
        public int FarmerID { get; set; }

        [ForeignKey("Product")]
        public int ProductID { get; set; }

        [Required]
        [StringLength(50)]
        public string TransactionType { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(100)]
        public string PaymentMethod { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual OrdersTB Order { get; set; }
        public virtual FarmersTB Farmer { get; set; }
        public virtual ProductsINV Product { get; set; }
    }
}