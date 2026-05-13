using Newtonsoft.Json;
using backend.Services.Inventarios;
using backend.Services.Tiendas;

namespace backend.Middleware.Inventarios
{
    public class TransferirProductoMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;

        public TransferirProductoMiddleware(RequestDelegate next, IServiceScopeFactory scopeFactory)
        {
            _next = next;
            _scopeFactory = scopeFactory;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Solo procesar PUT
            if (context.Request.Method == HttpMethods.Put)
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
                        var inventarioService = scope.ServiceProvider.GetRequiredService<IInventarioService>();
                        var inventarioExiste = await inventarioService.ExisteInventarioAsync(id);

                        context.Items["inventario"] = inventarioExiste;

                        if (inventarioExiste == null)
                        {
                            context.Response.StatusCode = 404; // Not Found
                            await context.Response.WriteAsync(JsonConvert.SerializeObject(new
                            {
                                success = false,
                                message = "El inventario no existe."
                            }));
                            return;
                        }

                        if (!string.IsNullOrEmpty(context.Request.ContentType) &&
                            context.Request.ContentType.Contains("multipart/form-data"))
                        {
                            var form = await context.Request.ReadFormAsync();

                            // Obtener los valores de los campos
                            var tiendaATransferir = form["storeName"].FirstOrDefault();
                            var cantidadATransferir = form["cantidad"].FirstOrDefault();

                            if (string.IsNullOrEmpty(tiendaATransferir))
                            {
                                context.Response.StatusCode = 400;
                                await context.Response.WriteAsync(JsonConvert.SerializeObject(new
                                {
                                    success = false,
                                    message = "El nombre de la tienda es obligatorio."
                                }));
                                return;
                            }

                            var dbContext = scope.ServiceProvider.GetRequiredService<ITiendaService>();
                            var GetTiendaId = await dbContext.GetTiendaIdAsync(tiendaATransferir);
                            
                            context.Items["tiendaATransferir"] = GetTiendaId;
                            context.Items["cantidadATransferir"] = cantidadATransferir;
                            
                            //Datos de la tienda de la que se transfiere
                            var productoObjetivoId = inventarioExiste.Product.Id;
                            var productoObjetivo = inventarioExiste.Product.Name;
                            var tiendaObjetivoId = inventarioExiste.Tienda.Id;
                            var tiendaObjetivo = inventarioExiste.Tienda.Name; 
                            var cantidadObjetivo = inventarioExiste.Quantity;
                            var cantidadMinimaObjetivo = inventarioExiste.MinStock;


                            // Verificamos si alguno de los valores es nulo o vacío
                            if (string.IsNullOrEmpty(cantidadATransferir))
                            {
                                context.Response.StatusCode = 400;
                                await context.Response.WriteAsync(JsonConvert.SerializeObject(new
                                {
                                    success = false,
                                    message = "Faltan datos como la cantidad para transferir el producto."
                                }));
                                return;
                            }else if(!int.TryParse(cantidadATransferir, out int cantidadATransferirInt)){
                                context.Response.StatusCode = 400;
                                await context.Response.WriteAsync(JsonConvert.SerializeObject(new
                                {
                                    success = false,
                                    message = "La cantidad a transferir debe ser un número válido."
                                }));
                                return;
                            }else{
                                if(cantidadATransferirInt > cantidadObjetivo){
                                    context.Response.StatusCode = 400;
                                    await context.Response.WriteAsync(JsonConvert.SerializeObject(new
                                    {
                                        success = false,
                                        message = $"Solo hay {cantidadObjetivo} unidades disponibles en la tienda de origen."
                                    }));
                                    return;
                                }else if(cantidadATransferirInt > (cantidadObjetivo - cantidadMinimaObjetivo)){
                                    context.Response.StatusCode = 400;
                                    await context.Response.WriteAsync(JsonConvert.SerializeObject(new
                                    {
                                        success = false,
                                        message = $"La cantidad a transferir no puede superar las unidades disponibles después de cumplir con el mínimo de stock {cantidadMinimaObjetivo} en la tienda de destino."
                                    }));
                                    return;
                                }
                            }
                        }
                    }
                }
                else
                {
                    context.Response.StatusCode = 400; // Bad Request
                    await context.Response.WriteAsync(JsonConvert.SerializeObject(new
                    {
                        success = false,
                        message = "El id del inventario es necesario para transferir productos."
                    }));
                    return;
                }
            }
            await _next(context);
        }
    }
}
