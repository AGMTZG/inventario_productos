using backend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services.Inventarios
{
    public interface IInventarioService
    {
        Task<(IEnumerable<Inventario> inventarios, int total)> GetInventarioAsync(string query, string tiendaSelected, int limit, int skip, string sortField, string sortOrder);
        Task<Inventario?> ExisteInventarioAsync(int Id);
        Task<(Inventario origenActualizado, Inventario destinoActualizado)> TransferirInventarioAsync(int idOrigen, Inventario tiendaOrigen, int tiendaDestino, int cantidad);
    }
}
