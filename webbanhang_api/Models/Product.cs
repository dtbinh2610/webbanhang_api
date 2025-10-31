using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webbanhang_api.Models
{
    public class Product
    {
        [Key]
        [Required]
        public int id { get; set; }
        [Required]
        [Column(TypeName="nvarchar(200)")]
        public required string name { get; set; }
        [Column(TypeName ="varchar(100)")]
        [Required]
        public required string image { get; set; }
        [ForeignKey(nameof(Category))]
        public int categoryId { get; set; }
        
       
        public Category Category { get; set; } 

        [Required]
        public int quantity { get; set; }
        [Required]
        public required double price { get; set; }
    }
}
