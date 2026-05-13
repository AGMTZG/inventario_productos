using backend.Models;
using backend.Services.Tiendas;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Controllers
{
    [ApiController]
    [Route("tiendas")]
    public class TiendaController : ControllerBase
    {
        private readonly ITiendaService _tiendaService;

        public TiendaController(ITiendaService tiendaService)
        {
            _tiendaService = tiendaService;
        }

        [HttpGet("Todastiendas")]
        public async Task<IActionResult> Todastiendas()
        {
            try{
                var tiendas = await _tiendaService.GetTiendasAsync();
                
                return Ok(new { items = tiendas});
            }catch(Exception ex){
                return StatusCode(500, new { error = "Error al obtener tiendas", message = ex.Message });
            }
        }
    }
}
