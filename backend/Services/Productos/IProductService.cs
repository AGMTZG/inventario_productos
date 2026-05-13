using backend.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Services.Productos
{
    public interface IProductService
    {
        Task<(IEnumerable<Product> products, int total)> GetProductsAsync(string query, string categoriaSelected, int limit, int skip, string sortField, string sortOrder);
        Task <string[]>  GetAllCategoriasAsync();
        Task<Product> CreateProductAsync(Product product);
        Task<bool> ExisteProductoAsync(int productId);
        Task<Product?> EditProductAsync(int productId, Product product);
        Task<bool> EliminarProductAsync(int productId);
    }
}
