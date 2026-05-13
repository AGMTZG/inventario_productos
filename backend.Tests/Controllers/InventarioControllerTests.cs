using Xunit;
using Moq;
using backend.Controllers;
using backend.Services.Inventarios;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace backend.Tests.Controllers
{
    public class InventarioControllerTests
    {
        [Fact]
        public async Task GetInventarioTest()
        {
            var mockService = new Mock<IInventarioService>();

            mockService.Setup(s => s.GetInventarioAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<string>()
            ))
            .ReturnsAsync((inventarios: new List<Inventario> {
                new Inventario {
                    Id = 1,
                    ProductId = 1,
                    Product = new Product {
                        Id = 1,
                        Name = "Laptop",
                        Description = "Laptop X",
                        Category = "Electrónica",
                        Price = "1000",
                        Sku = "LAP123"
                    },
                    StoreId = 1,
                    Tienda = new Tienda {
                        Id = 1,
                        Name = "Tienda Central",
                        Location = "Ciudad"
                    },
                    Quantity = 10,
                    MinStock = 2
                }
            }, total: 1));

            var controller = new InventarioController(mockService.Object);

            var result = await controller.GetInventario();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var json = System.Text.Json.JsonSerializer.Serialize(okResult.Value);
            var data = System.Text.Json.JsonSerializer.Deserialize<InventarioResponse>(
                json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            Assert.Equal(1, data.Total);
            Assert.Single(data.Items);        
        }

        [Fact]
        public async Task TransferirInventarioTest()
        {
            var mockService = new Mock<IInventarioService>();

            var inventarioOrigen = new Inventario
            {
                Id = 1,
                ProductId = 1,
                Quantity = 10
            };

            var inventarioDestino = new Inventario
            {
                Id = 2,
                ProductId = 1,
                Quantity = 5
            };

            mockService.Setup(s => s.TransferirInventarioAsync(
                It.IsAny<int>(),
                It.IsAny<Inventario>(),
                It.IsAny<int>(),
                It.IsAny<int>()
            )).ReturnsAsync((inventarioOrigen, inventarioDestino));

            var controller = new InventarioController(mockService.Object);

            var httpContext = new DefaultHttpContext();
            httpContext.Items["inventario"] = inventarioOrigen;
            httpContext.Items["tiendaATransferir"] = 2;
            httpContext.Items["cantidadATransferir"] = 3;

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            var result = await controller.TransferirInventario(1);
            var okResult = Assert.IsType<OkObjectResult>(result);
            var json = JsonSerializer.Serialize(okResult.Value);
            var response = System.Text.Json.JsonSerializer.Deserialize<TransferResponse>(
                json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            Assert.True(response!.Success);
            Assert.Equal("Transferencia hecha exitosamente", response.Message);
            Assert.NotNull(response.Origen);
            Assert.NotNull(response.Destino);

            mockService.Verify(s => s.TransferirInventarioAsync(1, inventarioOrigen, 2, 3), Times.Once);
        }
    }

    public class InventarioResponse
    {
        public IEnumerable<Inventario> Items { get; set; } = new List<Inventario>();
        public int Total { get; set; }
    }

    public class TransferResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public Inventario Origen { get; set; } = null!;
        public Inventario Destino { get; set; } = null!;
    }
}
