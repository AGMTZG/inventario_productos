using Xunit;
using backend.Models;
using backend.Services.Inventarios;
using backend.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace backend.Tests.Services
{
    public class InventarioServiceTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task GetInventarioAsync_Should_Return_Inventarios()
        {
            var context = GetDbContext();
            var product = new Product { Name = "Laptop", Description = "Laptop X", Category = "Electrónica", Price = "1000", Sku = "LAP123" };
            var tienda = new Tienda { Name = "Tienda Central", Location = "Ciudad" };
            context.Products.Add(product);
            context.Tiendas.Add(tienda);
            await context.SaveChangesAsync();

            context.Inventarios.Add(new Inventario
            {
                ProductId = product.Id,
                Product = product,
                StoreId = tienda.Id,
                Tienda = tienda,
                Quantity = 10,
                MinStock = 2
            });
            await context.SaveChangesAsync();

            var service = new InventarioService(context);

            var (inventarios, total) = await service.GetInventarioAsync("", "", 10, 0, "PRODUCT", "ASC");

            Assert.Single(inventarios);
            Assert.Equal(10, inventarios.First().Quantity);
            Assert.Equal(1, total);
        }

        [Fact]
        public async Task ExisteInventarioAsync_Should_Return_Inventario_If_Exists()
        {
            var context = GetDbContext();
            var product = new Product { Name = "Laptop", Description = "Laptop X", Category = "Electrónica", Price = "1000", Sku = "LAP123" };
            var tienda = new Tienda { Name = "Tienda Central", Location = "Ciudad" };
            context.Products.Add(product);
            context.Tiendas.Add(tienda);
            await context.SaveChangesAsync();

            var inventario = new Inventario
            {
                ProductId = product.Id,
                Product = product,
                StoreId = tienda.Id,
                Tienda = tienda,
                Quantity = 10,
                MinStock = 2
            };
            context.Inventarios.Add(inventario);
            await context.SaveChangesAsync();

            var service = new InventarioService(context);

            var result = await service.ExisteInventarioAsync(inventario.Id);

            Assert.NotNull(result);
            Assert.Equal(inventario.Quantity, result.Quantity);
        }

        [Fact]
        public async Task TransferirInventarioAsync_Should_Transfer_Quantity_And_Create_If_Not_Exists()
        {
            var context = GetDbContext();
            var product = new Product { Name = "Laptop", Description = "Laptop X", Category = "Electrónica", Price = "1000", Sku = "LAP123" };
            var tiendaOrigen = new Tienda { Name = "Origen", Location = "Ciudad" };
            var tiendaDestino = new Tienda { Name = "Destino", Location = "Ciudad" };
            context.Products.Add(product);
            context.Tiendas.AddRange(tiendaOrigen, tiendaDestino);
            await context.SaveChangesAsync();

            var inventarioOrigen = new Inventario
            {
                ProductId = product.Id,
                Product = product,
                StoreId = tiendaOrigen.Id,
                Tienda = tiendaOrigen,
                Quantity = 10,
                MinStock = 2
            };
            context.Inventarios.Add(inventarioOrigen);
            await context.SaveChangesAsync();

            var service = new InventarioService(context);

            var (origenActualizado, destinoActualizado) = await service.TransferirInventarioAsync(
                inventarioOrigen.Id,
                inventarioOrigen,
                tiendaDestino.Id,
                5
            );

            Assert.Equal(5, origenActualizado.Quantity); 
            Assert.Equal(5, destinoActualizado.Quantity); 

            Assert.Equal(3, context.Movimientos.Count());
        }

        [Fact]
        public async Task TransferirInventarioAsync_Should_Throw_Exception_If_Origen_Not_Exists()
        {
            var context = GetDbContext();
            var product = new Product { Name = "Laptop", Description = "Laptop X", Category = "Electrónica", Price = "1000", Sku = "LAP123" };
            var tiendaOrigen = new Tienda { Name = "Origen", Location = "Ciudad" };
            var tiendaDestino = new Tienda { Name = "Destino", Location = "Ciudad" };
            context.Products.Add(product);
            context.Tiendas.AddRange(tiendaOrigen, tiendaDestino);
            await context.SaveChangesAsync();

            var inventarioOrigen = new Inventario
            {
                Id = 999, 
                ProductId = product.Id,
                Product = product,
                StoreId = tiendaOrigen.Id,
                Tienda = tiendaOrigen,
                Quantity = 10,
                MinStock = 2
            };

            var service = new InventarioService(context);

            await Assert.ThrowsAsync<Exception>(async () =>
            {
                await service.TransferirInventarioAsync(inventarioOrigen.Id, inventarioOrigen, tiendaDestino.Id, 5);
            });
        }
    }
}
