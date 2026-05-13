using Newtonsoft.Json;

namespace backend.Middleware.Productos
{
    public class CrearProductoMiddleware
    {
        private readonly RequestDelegate _next;

        public CrearProductoMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Method == HttpMethods.Post &&
                !string.IsNullOrEmpty(context.Request.ContentType) &&
                context.Request.ContentType.Contains("multipart/form-data"))
            {
                var form = await context.Request.ReadFormAsync();

                // Obtener los valores de los campos
                var name = form["name"].FirstOrDefault();
                var description = form["description"].FirstOrDefault();
                var category = form["category"].FirstOrDefault();
                var price = form["price"].FirstOrDefault();
                var sku = form["sku"].FirstOrDefault();

                // Verificamos si alguno de los valores es nulo o vacío
                if (string.IsNullOrEmpty(name) ||
                    string.IsNullOrEmpty(description) ||
                    string.IsNullOrEmpty(category) ||
                    string.IsNullOrEmpty(price) ||
                    string.IsNullOrEmpty(sku))
                {
                    context.Response.StatusCode = 400;
                    await context.Response.WriteAsync(JsonConvert.SerializeObject(new
                    {
                        success = false,
                        message = "Faltan datos necesarios para crear el producto."
                    }));
                    return;
                }
            }

            await _next(context);
        }
    }
}
