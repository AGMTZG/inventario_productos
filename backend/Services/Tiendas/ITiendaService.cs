using backend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services.Tiendas
{
    public interface ITiendaService
    {
        Task <string[]> GetTiendasAsync();
        Task <int?> GetTiendaIdAsync(string tiendaATransferir);
    }
}
