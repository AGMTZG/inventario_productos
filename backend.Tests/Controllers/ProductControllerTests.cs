using Xunit;
using Moq;
using backend.Controllers;
using backend.Services.Productos;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Text.Json;

namespace backend.Tests.Controllers
{
    public class ProductControllerTests
    {
        [Fact]
        public async Task GetProductsTest()
        {
            var mockService = new Mock<IProductService>();

            mockService.Setup(s => s.GetProductsAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<string>(),
                It.IsAny<string>()
            ))
            .ReturnsAsync((products: new List<Product> {
                new Product { Id = 1, Name = "Laptop", Description = "Laptop X", Category = "Electrónica", Price = "1000", Sku = "LAP123" }
            }, total: 1));

            var controller = new ProductController(mockService.Object);

            var result = await controller.GetProducts();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var json = System.Text.Json.JsonSerializer.Serialize(okResult.Value);
            var data = System.Text.Json.JsonSerializer.Deserialize<ProductsResponse>(
                json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            Assert.Equal(1, data.Total);
            Assert.Single(data.Items);        
        }

        [Fact]
        public async Task GetAllCategoriasTest()
        {
            var mockService = new Mock<IProductService>();

            mockService.Setup(s => s.GetAllCategoriasAsync())
               .ReturnsAsync(new string[] { "Electrónica", "Hogar", "Ropa" });

            var controller = new ProductController(mockService.Object);
    
            var result = await controller.GetCategorias();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var json = JsonSerializer.Serialize(okResult.Value);
            var data = JsonSerializer.Deserialize<CategoriasResponse>(
                json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            Assert.Contains("Electrónica", data.Items);
            Assert.Contains("Hogar", data.Items);
            Assert.Contains("Ropa", data.Items);
            Assert.Equal(3, data.Items.Length);
        }

        [Fact]
        public async Task CreateProductTest()
        {
            var mockService = new Mock<IProductService>();
        
            var newProduct = new Product 
            { 
                Id = 1, 
                Name = "Laptop", 
                Description = "Laptop X", 
                Category = "Electrónica", 
                Price = "1000", 
                Sku = "LAP123" 
            };
        
            mockService.Setup(s => s.CreateProductAsync(It.IsAny<Product>()))
                       .ReturnsAsync(newProduct);
        
            var controller = new ProductController(mockService.Object);
        
            var result = await controller.CreateProduct(newProduct);
        
            var okResult = Assert.IsType<OkObjectResult>(result);
        
            var json = System.Text.Json.JsonSerializer.Serialize(okResult.Value);
            var data = System.Text.Json.JsonSerializer.Deserialize<CreateProductResponse>(
                json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );
        
            Assert.True(data.Success);
            Assert.Equal("Producto creado exitosamente", data.Message);
            Assert.Equal(newProduct.Id, data.Product.Id);
            Assert.Equal(newProduct.Name, data.Product.Name);
            Assert.Equal(newProduct.Description, data.Product.Description);
            Assert.Equal(newProduct.Category, data.Product.Category);
            Assert.Equal(newProduct.Price, data.Product.Price);
            Assert.Equal(newProduct.Sku, data.Product.Sku);
        }

        [Fact]
        public async Task UpdateProductTest()
        {
            var mockService = new Mock<IProductService>();

            var productId = 1;
            var updatedProduct = new Product
            {
                Id = productId,
                Name = "Laptop Actualizada",
                Description = "Laptop X Actualizada",
                Category = "Electrónica",
                Price = "1200",
                Sku = "LAP123A"
            };

            mockService.Setup(s => s.EditProductAsync(productId, It.IsAny<Product>()))
                       .ReturnsAsync(updatedProduct);

            var controller = new ProductController(mockService.Object);

            var result = await controller.EditProduct(productId, updatedProduct);

            var okResult = Assert.IsType<OkObjectResult>(result);

            var json = System.Text.Json.JsonSerializer.Serialize(okResult.Value);
            var data = System.Text.Json.JsonSerializer.Deserialize<UpdateProductResponse>(
                json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            Assert.True(data.Success);
            Assert.Equal("Producto editado exitosamente", data.Message);
            Assert.Equal(updatedProduct.Id, data.Product.Id);
            Assert.Equal(updatedProduct.Name, data.Product.Name);
            Assert.Equal(updatedProduct.Description, data.Product.Description);
            Assert.Equal(updatedProduct.Category, data.Product.Category);
            Assert.Equal(updatedProduct.Price, data.Product.Price);
            Assert.Equal(updatedProduct.Sku, data.Product.Sku);
        }

        [Fact]
        public async Task DeleteProductTest()
        {
            var mockService = new Mock<IProductService>();
            var productId = 1;

            mockService.Setup(s => s.EliminarProductAsync(productId))
                       .ReturnsAsync(true);

            var controller = new ProductController(mockService.Object);

            var result = await controller.DeleteProduct(productId);

            var okResult = Assert.IsType<OkObjectResult>(result);

            var json = System.Text.Json.JsonSerializer.Serialize(okResult.Value);
            var data = System.Text.Json.JsonSerializer.Deserialize<DeleteProductResponse>(
                json,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            Assert.True(data.Success);
            Assert.Equal("Producto eliminado exitosamente", data.Message);
        }
    }

    public class ProductsResponse
    {
        public IEnumerable<Product> Items { get; set; } = new List<Product>();
        public int Total { get; set; }
    }

    public class CategoriasResponse
    {
        public string[] Items { get; set; } = new string[0];
    }

    public class CreateProductResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public Product Product { get; set; } = new Product();
    }

    public class UpdateProductResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public Product Product { get; set; } = new Product();
    }

    public class DeleteProductResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
    }
}
