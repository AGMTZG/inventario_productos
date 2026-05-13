using System.ComponentModel.DataAnnotations;

namespace backend.Models
{
   public class Tienda
   {
     [Key]
     public int Id { get; set; }

     [Required]
     public string Name { get; set; } = string.Empty;

     [Required]
     public string Location { get; set; } = string.Empty;
   }
}
