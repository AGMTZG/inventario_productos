using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Inventarios
{
    public class InventarioService : IInventarioService
    {
        private readonly AppDbContext _context;

        public InventarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<Inventario> inventarios, int total)> GetInventarioAsync(
            string query, string tiendaSelected, int limit, int skip, string sortField, string sortOrder)
        {
            var inventarioQuery = _context.Inventarios
                .Include(i => i.Product)
                .Include(i => i.Tienda)
                .AsQueryable();

            // Búsqueda por nombre del producto o tienda
            if (!string.IsNullOrWhiteSpace(query))
            {
                query = query.ToLower();
                inventarioQuery = inventarioQuery.Where(i =>
                    i.Product.Name.ToLower().Contains(query) ||
                    i.Quantity.ToString().Contains(query) ||
                    i.MinStock.ToString().Contains(query));
            }

            if (!string.IsNullOrEmpty(tiendaSelected))
            {
                tiendaSelected = tiendaSelected.Trim().ToLower();

                inventarioQuery = inventarioQuery.Where(i => i.Tienda.Name.ToLower() == tiendaSelected);
            }

            sortField = sortField?.ToUpperInvariant() ?? "ID";
            sortOrder = sortOrder?.ToUpperInvariant() ?? "ASC";

            // Ordenamiento
            switch (sortField)
            {
                case "PRODUCT":
                    inventarioQuery = sortOrder == "DESC"
                        ? inventarioQuery.OrderByDescending(i => i.Product.Name)
                        : inventarioQuery.OrderBy(i => i.Product.Name);
                    break;
                case "TIENDA":
                    inventarioQuery = sortOrder == "DESC"
                        ? inventarioQuery.OrderByDescending(i => i.Tienda.Name)
                        : inventarioQuery.OrderBy(i => i.Tienda.Name);
                    break;
                case "QUANTITY":
                    inventarioQuery = sortOrder == "DESC"
                        ? inventarioQuery.OrderByDescending(i => i.Quantity)
                        : inventarioQuery.OrderBy(i => i.Quantity);
                    break;
                case "MINSTOCK":
                    inventarioQuery = sortOrder == "DESC"
                        ? inventarioQuery.OrderByDescending(i => i.MinStock)
                        : inventarioQuery.OrderBy(i => i.MinStock);
                    break;
                default:
                    // Orden por ID como fallback
                    inventarioQuery = inventarioQuery.OrderBy(i => i.Id);
                    break;
            }

            var total = await inventarioQuery.CountAsync();

            var inventarios = await inventarioQuery
                .Skip(skip)
                .Take(limit)
                .ToListAsync();

            return (inventarios, total);
        }

        public async Task<Inventario?> ExisteInventarioAsync(int id)
        {
            return await _context.Inventarios
            .Include(i => i.Product)
            .Include(i => i.Tienda)
            .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<(Inventario origenActualizado, Inventario destinoActualizado)> TransferirInventarioAsync(int idOrigen, Inventario tiendaOrigen, int tiendaDestino, int cantidad)
        {
            var destino = await _context.Inventarios
            .Include(i => i.Product)
            .Include(i => i.Tienda)
            .FirstOrDefaultAsync(i => i.ProductId == tiendaOrigen.ProductId && i.StoreId == tiendaDestino);

            if (destino == null)
            {
                destino = new Inventario
                {
                    ProductId = tiendaOrigen.ProductId,
                    StoreId = tiendaDestino,
                    Quantity = cantidad,
                    MinStock = 0
                };
                _context.Inventarios.Add(destino);
            }
            else
            {
                destino.Quantity += cantidad;
            }

            var origen = await _context.Inventarios
            .Include(i => i.Product)
            .Include(i => i.Tienda)
            .FirstOrDefaultAsync(i => i.Id == idOrigen)!;

            if (origen == null)
            {
                throw new Exception("El inventario de origen no existe.");
            }

            origen.Quantity -= cantidad;

            _context.Entry(origen).State = EntityState.Modified;

            _context.Movimientos.AddRange(new Movimiento[]
            {
                new Movimiento
                {
                    ProductId = tiendaOrigen.ProductId,
                    Type = MovimientoTipo.OUT,
                    Quantity = cantidad,
                    SourceStoreId = idOrigen,
                    TargetStoreId = null,
                    Timestamp = DateTime.UtcNow
                },
                new Movimiento
                {
                    ProductId = tiendaOrigen.ProductId,
                    Type = MovimientoTipo.IN,
                    Quantity = cantidad,
                    SourceStoreId = null,
                    TargetStoreId = tiendaDestino,
                    Timestamp = DateTime.UtcNow
                },
                new Movimiento
                {
                    ProductId = tiendaOrigen.ProductId,
                    Type = MovimientoTipo.TRANSFER,
                    Quantity = cantidad,
                    SourceStoreId = idOrigen,
                    TargetStoreId = tiendaDestino,
                    Timestamp = DateTime.UtcNow
                }
            });

            await _context.SaveChangesAsync();

            return (origen, destino);
        }
    }
}
