using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }

        public DbSet<Tienda> Tiendas { get; set; }

        public DbSet<Inventario> Inventarios { get; set; }

        public DbSet<Movimiento> Movimientos { get; set; }
    }
}
