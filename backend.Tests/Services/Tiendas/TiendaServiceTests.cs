using Xunit;
using backend.Services.Tiendas;
using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace backend.Tests.Services
{
    public class TiendaServiceTests
    {
        private AppDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(System.Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task GetTiendasAsync_Should_Return_All_Tiendas_Ordered()
        {
            var context = GetDbContext();
            context.Tiendas.AddRange(
                new Tienda { Name = "Tienda 2", Location = "Ciudad A" },
                new Tienda { Name = "Tienda 10", Location = "Ciudad B" },
                new Tienda { Name = "Tienda 1", Location = "Ciudad C" }
            );
            await context.SaveChangesAsync();

            var service = new TiendaService(context);

            var tiendas = await service.GetTiendasAsync();

            Assert.Equal(3, tiendas.Length);
            Assert.Equal("Tienda 1", tiendas[0]);
            Assert.Equal("Tienda 2", tiendas[1]);
            Assert.Equal("Tienda 10", tiendas[2]);
        }

        [Fact]
        public async Task GetTiendasAsync_Should_Return_EmptyArray_When_No_Tiendas()
        {
            var context = GetDbContext();
            var service = new TiendaService(context);

            var tiendas = await service.GetTiendasAsync();

            Assert.NotNull(tiendas);
            Assert.Empty(tiendas);
        }

        [Fact]
        public async Task GetTiendaIdAsync_Should_Return_Correct_Id()
        {
            var context = GetDbContext();
            var tienda = new Tienda { Name = "Tienda X", Location = "Ciudad" };
            context.Tiendas.Add(tienda);
            await context.SaveChangesAsync();

            var service = new TiendaService(context);

            var id = await service.GetTiendaIdAsync("Tienda X");

            Assert.Equal(tienda.Id, id);
        }

        [Fact]
        public async Task GetTiendaIdAsync_Should_Return_Null_If_Not_Found()
        {
            var context = GetDbContext();
            var service = new TiendaService(context);

            var id = await service.GetTiendaIdAsync("Tienda No Existe");

            Assert.Null(id);
        }
    }
}
