using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Tiendas
{
    public class TiendaService : ITiendaService
    {
        private readonly AppDbContext _context;

        public TiendaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string[]> GetTiendasAsync(){
            var tiendas = await _context.Tiendas
            .Select(t => t.Name)
            .Distinct()
            .ToArrayAsync();

            if (tiendas == null || tiendas.Length == 0) {
                return new string[0];
            }

            var orderedTiendas = tiendas
            .OrderBy(tienda => ExtractNumber(tienda))
            .ToArray();

            return orderedTiendas;
        }

        public async Task<int?> GetTiendaIdAsync(string tiendaATransferir)
        {
            var tienda = await _context.Tiendas
            .FirstOrDefaultAsync(t => t.Name == tiendaATransferir);

            return tienda?.Id;
        }

        private int ExtractNumber(string tiendaName)
        {
            var match = System.Text.RegularExpressions.Regex.Match(tiendaName, @"\d+");
            return match.Success ? int.Parse(match.Value) : 0;
        }
    }
}
