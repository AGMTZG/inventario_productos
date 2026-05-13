using Newtonsoft.Json;
using backend.Services.Productos;

public class EliminarProductoMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IServiceScopeFactory _scopeFactory;

    public EliminarProductoMiddleware(RequestDelegate next, IServiceScopeFactory scopeFactory)
    {
        _next = next;
        _scopeFactory = scopeFactory;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Solo procesar Delete
        if (context.Request.Method == HttpMethods.Delete)
        {
            // Obtener la URL completa
            var path = context.Request.Path.Value ?? string.Empty;

            // Dividir en segmentos por "/"
            var pathSegments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

            // Verificar si hay suficientes segmentos y el último es un número
            if (pathSegments.Length >= 2 && int.TryParse(pathSegments[^1], out int id))
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
                    var productoExiste = await productService.ExisteProductoAsync(id);

                    if (!productoExiste)
                    {
                        context.Response.StatusCode = 404; // Not Found
                        await context.Response.WriteAsync(JsonConvert.SerializeObject(new
                        {
                            success = false,
                            message = "El producto no existe."
                        }));
                        return;
                    }
                }
            }
            else
            {
                context.Response.StatusCode = 400; // Bad Request
                await context.Response.WriteAsync(JsonConvert.SerializeObject(new
                {
                    success = false,
                    message = "El id del producto es necesario para editar el producto."
                }));
                return;
            }
        }
        await _next(context);
    }
}
