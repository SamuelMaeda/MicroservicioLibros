// 📂 Edita MicroservicioLibros/Program.cs
using Microsoft.EntityFrameworkCore;
using MicroservicioLibros.Data;

var builder = WebApplication.CreateBuilder(args);

// Agregar DbContext
builder.Services.AddDbContext<LibroContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexionLibros")));

builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();
