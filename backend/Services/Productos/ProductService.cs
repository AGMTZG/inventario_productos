using backend.Data;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.Services.Productos
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(IEnumerable<Product> products, int total)> GetProductsAsync(string query, string categoriaSelected, int limit, int skip, string sortField, string sortOrder)
        {
            // Comenzamos la consulta
            var productsQuery = _context.Products.AsQueryable();

            // Agregar condiciones de búsqueda si el `query` no es nulo o vacío
            if (!string.IsNullOrEmpty(query))
            {
                productsQuery = productsQuery.Where(p =>
                    p.Name.Contains(query) ||
                    p.Description.Contains(query) ||
                    p.Sku.Contains(query));
            }

            if (!string.IsNullOrEmpty(categoriaSelected))
            {
                productsQuery = productsQuery.Where(p => p.Category.Contains(categoriaSelected));
            }

            sortField = sortField.ToUpper(); 

            // Ordenar según el campo y el orden
            if (sortField == "NAME")
            {
                productsQuery = sortOrder.ToUpper() == "DESC"
                    ? productsQuery.OrderByDescending(p => p.Name)
                    : productsQuery.OrderBy(p => p.Name);
            }
            else if (sortField == "DESCRIPTION")
            {
                productsQuery = sortOrder.ToUpper() == "DESC"
                    ? productsQuery.OrderByDescending(p => p.Description)
                    : productsQuery.OrderBy(p => p.Description);
            }
            else if (sortField == "CATEGORY")
            {
                productsQuery = sortOrder.ToUpper() == "DESC"
                    ? productsQuery.OrderByDescending(p => p.Category)
                    : productsQuery.OrderBy(p => p.Category);
            }
            else if (sortField == "PRICE")
            {
                productsQuery = sortOrder.ToUpper() == "DESC"
                    ? productsQuery.OrderByDescending(p => p.Price)
                    : productsQuery.OrderBy(p => p.Price);
            }
            else if (sortField == "SKU")
            {
                productsQuery = sortOrder.ToUpper() == "DESC"
                    ? productsQuery.OrderByDescending(p => p.Sku)
                    : productsQuery.OrderBy(p => p.Sku);
            }

            // Obtener total de productos que cumplen los criterios
            var total = await productsQuery.CountAsync();

            // Aplicar paginación (limite y desplazamiento)
            var products = await productsQuery
                .Skip(skip)
                .Take(limit)
                .ToListAsync();

            return (products, total);
        }

        public async Task<string[]> GetAllCategoriasAsync(){
            var categorias = await _context.Products
            .Select(p => p.Category)
            .Distinct()
            .ToArrayAsync();

            if (categorias == null || categorias.Length == 0) {
                return new string[0];
            }


            return categorias;
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return product;
        }

        public async Task<bool> ExisteProductoAsync(int productId)
        {
            return await _context.Products.AnyAsync(p => p.Id == productId);
        }

        public async Task<Product?> EditProductAsync(int productId, Product product)
        {
            // Buscar el producto y actualizar los valores
            var existingProduct = await _context.Products.FindAsync(productId);

            if (existingProduct == null){
                return null;
            }else{
                // Actualizar los campos del producto con los valores proporcionados
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Category = product.Category;
                existingProduct.Price = product.Price;
                existingProduct.Sku = product.Sku;

                // Guardar los cambios en la base de datos
                await _context.SaveChangesAsync();

                return existingProduct;
            }
        }

        public async Task<bool> EliminarProductAsync(int productId)
        {
            var producto = await _context.Products.FindAsync(productId);
    
            if (producto == null){
                return false;
            }

            _context.Products.Remove(producto);
            await _context.SaveChangesAsync();
            return true; 
        }
    }
}
