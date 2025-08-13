using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AniLink.Models
{
    public class OrdersTB
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderID { get; set; }

        // Buyer
        public int BuyerID { get; set; }
        [ForeignKey(nameof(BuyerID))]
        public virtual BuyersTB Buyer { get; set; }

        // Product
        public int ProductID { get; set; }
        [ForeignKey(nameof(ProductID))]
        public virtual ProductsINV Product { get; set; }

        // Farmer
        public int FarmerID { get; set; }
        [ForeignKey(nameof(FarmerID))]
        public virtual FarmersTB Farmer { get; set; }

        // Courier
        public int? CourierID { get; set; }
        [ForeignKey(nameof(CourierID))]
        public virtual Courier Courier { get; set; }

        public int QuantityOrdered { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public DateTime? DeliveryDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        [StringLength(255)]
        public string DeliveryAddress { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; }
    }
}
