using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TraSuaLyLyMVC.Models
{
    [Table("Products")]
    public class Product
    {
        public Product()
        {
            OrderDetails = new HashSet<OrderDetail>();
        }

        [Key]
        public int ProductID { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        [Required]
        public decimal Price { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(100)]
        public string Category { get; set; }

        [StringLength(50)]
        public string Badge { get; set; }

        [StringLength(500)]
        public string ImageUrl { get; set; }

        [StringLength(300)]
        public string Ingredients { get; set; }

        [StringLength(100)]
        public string Recommend { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
