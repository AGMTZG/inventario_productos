using backend.Models;
using backend.Services.Inventarios;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Controllers
{
    [ApiController]
    [Route("inventarios")]
    public class InventarioController : ControllerBase
    {
        private readonly IInventarioService _inventarioService;

        public InventarioController(IInventarioService inventarioService)
        {
            _inventarioService = inventarioService;
        }

        [HttpGet]
        public async Task<IActionResult> GetInventario([FromQuery] string query = "", [FromQuery] string tiendaSelected = "",  [FromQuery] string limit = "10", [FromQuery] string skip = "0", [FromQuery] string sortField = "name", [FromQuery] string sortOrder = "ASC")
        {
            try{
                // Convertir los valores de limit y skip a numéricos
                var numericLimit = int.TryParse(limit, out int l) ? l : int.Parse(limit);
                var numericSkip = int.TryParse(skip, out int s) ? s : int.Parse(skip);

                var (inventarios, totalInventarios) = await _inventarioService.GetInventarioAsync(query, tiendaSelected, numericLimit, numericSkip, sortField, sortOrder);
                
                return Ok(new { items = inventarios, total = totalInventarios });
            }catch(Exception ex){
                return StatusCode(500, new { error = "Error al obtener inventarios", message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> TransferirInventario([FromRoute] int id)
        {
            try{
                var tiendaOrigen = HttpContext.Items["inventario"] as Inventario;

                if (tiendaOrigen == null)
                {
                    return BadRequest(new { error = "El inventario no fue encontrado." });
                }

                int tiendaATransferir = Convert.ToInt32(HttpContext.Items["tiendaATransferir"]);
                int cantidadATransferir = Convert.ToInt32(HttpContext.Items["cantidadATransferir"]);

                var (origenActualizado, destinoActualizado) = await _inventarioService.TransferirInventarioAsync(id, tiendaOrigen, tiendaATransferir, cantidadATransferir);
                
                return Ok(new { success = true, message = "Transferencia hecha exitosamente", origen = origenActualizado, destino = destinoActualizado });
            }catch(Exception ex){
                return StatusCode(500, new
                {
                    error = "Error al obtener inventarios",
                    message = ex.Message,
                    inner = ex.InnerException?.Message
                });   
            }
        }
    }
}
