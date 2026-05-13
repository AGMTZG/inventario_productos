using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
   public class Product
   {
     [Key]
     public int Id { get; set; }

     [Required]
     public string Name { get; set; } = string.Empty;

     [Required]
     public string Description { get; set; } = string.Empty;

     [Required]
     public string Category { get; set; } = string.Empty;

     [Required]
     public string Price { get; set; } = string.Empty;

     [Required]
     public string Sku { get; set; } = string.Empty;
   }
}
