using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models
{
   public class Inventario
   {
     [Key]
     public int Id { get; set; }

     [Required]
     public int ProductId { get; set; }

     [ForeignKey("ProductId")]
     public Product Product { get; set; } = null!;

     [Required]
     public int StoreId { get; set; }

     [ForeignKey("StoreId")]
     public Tienda Tienda { get; set; } = null!;

     [Required]
     public int Quantity { get; set; } = 0;

     [Required]
     public int MinStock { get; set; } = 0;
   }
}
