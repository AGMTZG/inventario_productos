using backend.Models;
using backend.Services.Productos;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Controllers
{
    [ApiController]
    [Route("products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] string query = "", [FromQuery] string categoriaSelected = "",  [FromQuery] string limit = "10", [FromQuery] string skip = "0", [FromQuery] string sortField = "name", [FromQuery] string sortOrder = "ASC")
        {
            try{
                // Convertir los valores de limit y skip a numéricos
                var numericLimit = int.TryParse(limit, out int l) ? l : int.Parse(limit);
                var numericSkip = int.TryParse(skip, out int s) ? s : int.Parse(skip);

                var (products, totalProducts) = await _productService.GetProductsAsync(query, categoriaSelected, numericLimit, numericSkip, sortField, sortOrder);
                
                return Ok(new { items = products, total = totalProducts });
            }catch(Exception ex){
                return StatusCode(500, new { error = "Error al obtener productos", message = ex.Message });
            }
        }

        [HttpGet("Todascategorias")]
        public async Task<IActionResult> GetCategorias()
        {
            try{
                var categorias = await _productService.GetAllCategoriasAsync();
                
                return Ok(new { items = categorias });
            }catch(Exception ex){
                return StatusCode(500, new { error = "Error al obtener categorías", message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromForm] Product product)
        {
            try{
                var createdProduct = await _productService.CreateProductAsync(product);
                return Ok(new { success = true, message = "Producto creado exitosamente", product = createdProduct });
            }catch(Exception ex){
                return StatusCode(500, new { error = "Error al crear productos", message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditProduct([FromRoute] int id, [FromForm] Product product)
        {
            try{
                var updatedProduct = await _productService.EditProductAsync(id, product);
                return Ok(new { success = true, message = "Producto editado exitosamente", product = updatedProduct });
            }catch(Exception ex){
                return StatusCode(500, new { error = "Error al editar productos", message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] int id)
        {
            try{
                var deleteProduct = await _productService.EliminarProductAsync(id);
                return Ok(new { success = true, message = "Producto eliminado exitosamente"});
            }catch(Exception ex){
                return StatusCode(500, new { error = "Error al eliminar productos", message = ex.Message });
            }
        }
    }
}
