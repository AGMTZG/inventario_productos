using Xunit;
using backend.Models;
using backend.Services.Productos;
using backend.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace backend.Tests.Services
{
    public class ProductServiceTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task GetProductsTests()
        {
            var context = GetDbContext();
            context.Products.Add(new Product { Name = "Laptop", Description = "Gaming", Category = "Electrónica", Price = "1000", Sku = "LAP123" });
            context.Products.Add(new Product { Name = "Silla", Description = "Oficina", Category = "Hogar", Price = "200", Sku = "SIL456" });
            context.Products.Add(new Product { Name = "Mesa", Description = "Comedor", Category = "Hogar", Price = "300", Sku = "MES789" });
            await context.SaveChangesAsync();

            var service = new ProductService(context);

            var (products, total) = await service.GetProductsAsync("Laptop", "", 10, 0, "Name", "ASC");

            Assert.Single(products);
            Assert.Equal("Laptop", products.First().Name);
            Assert.Equal(1, total);
        }

        [Fact]
        public async Task GetAllCategoriasTest()
        {
            var context = GetDbContext();
            context.Products.Add(new Product { Name = "Prod1", Category = "Electrónica", Price = "100", Sku = "A1" });
            context.Products.Add(new Product { Name = "Prod2", Category = "Hogar", Price = "200", Sku = "B1" });
            context.Products.Add(new Product { Name = "Prod3", Category = "Electrónica", Price = "300", Sku = "C1" });
            await context.SaveChangesAsync();

            var service = new ProductService(context);

            var categorias = await service.GetAllCategoriasAsync();

            Assert.Contains("Electrónica", categorias);
            Assert.Contains("Hogar", categorias);
            Assert.Equal(2, categorias.Length);
        }

        [Fact]
        public async Task EditProductTests()
        {
            var context = GetDbContext();
            var product = new Product { Name = "Old", Description = "Desc", Category = "Cat", Price = "100", Sku = "SKU1" };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var service = new ProductService(context);

            var updated = new Product { Name = "New", Description = "NewDesc", Category = "NewCat", Price = "200", Sku = "SKU2" };

            var result = await service.EditProductAsync(product.Id, updated);

            Assert.NotNull(result);
            Assert.Equal("New", result.Name);
            Assert.Equal("200", result.Price);
        }

        [Fact]
        public async Task EliminarProductTests()
        {
            var context = GetDbContext();
            var product = new Product { Name = "DeleteMe", Description = "Desc", Category = "Cat", Price = "100", Sku = "SKU1" };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var service = new ProductService(context);

            var deleted = await service.EliminarProductAsync(product.Id);

            Assert.True(deleted);
            Assert.Empty(context.Products);
        }
    }
}
