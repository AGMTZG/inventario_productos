using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using backend;
using backend.Data;
using backend.Services.Productos;
using backend.Services.Inventarios;
using backend.Middleware.Productos;
using backend.Middleware.Inventarios;
using backend.Services.Tiendas;

var builder = WebApplication.CreateBuilder(args);

// Agregar controladores para API REST
builder.Services.AddControllers();

// Registrar el servicio ProductService
builder.Services.AddScoped<IProductService, ProductService>();

// Registrar el servicio InventarioService
builder.Services.AddScoped<IInventarioService, InventarioService>();

// Registrar el servicio TiendaService
builder.Services.AddScoped<ITiendaService, TiendaService>();

// Agregar servicios Swagger para documentación
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Habilitar CORS 
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

// Configurar Entity Framework Core con SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        Environment.GetEnvironmentVariable("DOTNET_CONNECTION_STRING") ?? 
        throw new InvalidOperationException("Connection string not found."),
        sqlOptions =>
        {
          sqlOptions.CommandTimeout(30);
          sqlOptions.EnableRetryOnFailure(3);
        }
    )
);

var app = builder.Build();

app.UseWhen(context => context.Request.Path.StartsWithSegments("/products"), appBuilder =>
{
    appBuilder.UseMiddleware<CrearProductoMiddleware>();
    appBuilder.UseMiddleware<EditarProductoMiddleware>();
    appBuilder.UseMiddleware<EliminarProductoMiddleware>();
});

app.UseWhen(context => context.Request.Path.StartsWithSegments("/inventarios"), appBuilder =>
{
    appBuilder.UseMiddleware<TransferirProductoMiddleware>();
});

// Usar Swagger si estamos en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Usar CORS
app.UseCors("AllowReactApp");

// Configurar el enrutamiento para las solicitudes HTTP
app.UseRouting();

// Middleware básico
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
