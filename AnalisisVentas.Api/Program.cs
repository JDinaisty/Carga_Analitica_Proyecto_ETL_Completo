using CargaAnalitica.Data.Context;
using CargaAnalitica.Data.Entities.Api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configura la conexión a la base de datos OLTP
builder.Services.AddDbContext<VentasOltpDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OltpDB")));

builder.Services.AddControllers();

// Agregar servicios de Swagger para documentar y probar la API fácilmente
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configurar el pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Habilitar mapeo de controladores
app.MapControllers();

app.Run();