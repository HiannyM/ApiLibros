using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using WebApi_Libros.Data;
using WebApi_Libros.Middleware;
using WebApi_Libros.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        // camelCase en lugar de PascalCase (estándar JS)
        opts.JsonSerializerOptions.PropertyNamingPolicy =
            JsonNamingPolicy.CamelCase;

        // Ignorar propiedades null
        opts.JsonSerializerOptions.DefaultIgnoreCondition =
            JsonIgnoreCondition.WhenWritingNull;

        // Manejar referencias circulares (útil con EF)
        opts.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;

        // Escritura con indentado (legible en dev)
        opts.JsonSerializerOptions.WriteIndented = true;
    });
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Libreria API",
        Version = "v1",
        Description = "API RESTful para gestión de libros",
        Contact = new OpenApiContact
        {
            Name = "Hianny Marte",
            Email = "angelich@gmail.com"
        }
    });

    // Incluir comentarios XML (ver paso 8)
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    c.IncludeXmlComments(xmlPath);
});

// Activar Swagger UI (solo en desarrollo)
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseInMemoryDatabase("LibrosDb"));

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();

app.UseCors("AllowAll"); 

app.UseMiddleware<ErrorHandlerMiddleware>();

// app.UseHttpsRedirection(); // déjalo comentado por ahora

app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Libros API v1");
        c.RoutePrefix = "";
    });
}

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!db.Libros.Any())
    {
        db.Libros.AddRange(
            new Libro { Titulo = "Clean Code", Autor = "Robert Martin", Disponible = true },
            new Libro { Titulo = "Refactoring", Autor = "Martin Fowler", Disponible = true },
            new Libro { Titulo = "Design Patterns", Autor = "GoF", Disponible = false }
        );

        db.SaveChanges();
    }
}

app.Run();