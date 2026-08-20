using IngelamAPI.Middleware;
using IngelamAPI.Infrastructure.DependencyInjection;
using IngelamAPI.Application.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// DI de la capa de Application que contiene servicios de negocio
builder.Services.AddApplication();
// DI de base de Infrastructure que contiene contexto de BD
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Registro de Middleware para manejo de excepciones
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
