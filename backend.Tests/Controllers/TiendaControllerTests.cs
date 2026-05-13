using Xunit;
using Moq;
using backend.Controllers;
using backend.Services.Tiendas;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text.Json;

namespace backend.Tests.Controllers
{
    public class TiendaControllerTests
    {
        [Fact]
        public async Task GetTiendasTest()
        {
            var mockService = new Mock<ITiendaService>();

            mockService.Setup(s => s.GetTiendasAsync())
                       .ReturnsAsync(new[] { "Tienda Central", "Sucursal Norte" });

            var controller = new TiendaController(mockService.Object);

            var result = await controller.Todastiendas();

            var okResult = Assert.IsType<OkObjectResult>(result);

            var json = System.Text.Json.JsonSerializer.Serialize(okResult.Value);
            var response = System.Text.Json.JsonSerializer.Deserialize<TiendasResponse>(
                json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            Assert.NotNull(response);
            Assert.Equal(2, response.Items.Length);
            Assert.Contains("Tienda Central", response.Items);
            Assert.Contains("Sucursal Norte", response.Items);

            mockService.Verify(s => s.GetTiendasAsync(), Times.Once);       
        }
    }

    public class TiendasResponse
    {
        public string[] Items { get; set; } = [];
    }
}
