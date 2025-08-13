using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace AniLink.Models
{
    public class BuyersTB
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BuyerID { get; set; }

        public string ApplicationUserId { get; set; }

        public ApplicationUser ApplicationUser { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        public string Contact { get; set; }

        [StringLength(255)]
        public string Address { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.Now;

        public virtual ICollection<OrdersTB> Orders { get; set; }
    }
}
