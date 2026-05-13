using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{

[ApiController]
[Route("health")]
public class ControladorEstado : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { 
            Status = "Sano", 
            Timestamp = DateTime.UtcNow,
            Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") 
        });
    }
}
}
