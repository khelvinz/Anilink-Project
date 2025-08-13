using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;  

namespace AniLink.Models
{
    public class FarmersTB
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FarmerID { get; set; }

        public string ApplicationUserId { get; set; }   // FK to ApplicationUser

        public ApplicationUser ApplicationUser { get; set; }  // navigation


        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [Required]
        [StringLength(255)]
        public string Location { get; set; }

        [Required]
        [StringLength(50)]
        public string Contact { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.Now;

        public virtual ICollection<ProductsINV> Products { get; set; }
        public virtual ICollection<OrdersTB> Orders { get; set; }
    }
}
