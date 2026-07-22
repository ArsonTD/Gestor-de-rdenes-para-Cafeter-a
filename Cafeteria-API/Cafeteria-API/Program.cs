using Cafeteria.Application;
using Cafeteria.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Registrar la capa de Infraestructura (DbContext PostgreSQL + repositorios).
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'DefaultConnection'.");
builder.Services.AddInfrastructure(connectionString);

// Registrar la capa de Aplicación (servicios de negocio).
builder.Services.AddApplication();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
