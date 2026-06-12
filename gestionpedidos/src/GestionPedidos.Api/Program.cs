using FluentValidation;
using FluentValidation.AspNetCore;
using GestionPedidos.Aplicacion.Abstracciones;
using GestionPedidos.Aplicacion.Validadores;
using GestionPedidos.Infraestructura.Persistencia;
using GestionPedidos.Infraestructura.Repositorios;
using GestionPedidos.Infraestructura.Servicios;
using GestionPedidos.Infraestructura.Tiempo;
using Microsoft.EntityFrameworkCore;

var constructor = WebApplication.CreateBuilder(args);

constructor.Services.AddControllers();
constructor.Services.AddOpenApi();

constructor.Services.AddDbContext<ContextoBd>(opciones =>
    opciones.UseInMemoryDatabase("GestionPedidos"));

constructor.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CrearPedidoValidador).Assembly));

constructor.Services.AddFluentValidationAutoValidation();
constructor.Services.AddValidatorsFromAssemblyContaining<CrearPedidoValidador>();

constructor.Services.AddScoped<IRepositorioPedidos, RepositorioPedidos>();
constructor.Services.AddScoped<IRepositorioClientes, RepositorioClientes>();
constructor.Services.AddScoped<IServicioCorreo, ServicioCorreo>();
constructor.Services.AddScoped<IServicioPago, ServicioPago>();
constructor.Services.AddSingleton<IReloj, RelojSistema>();

var app = constructor.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

// Asegura la creacion del esquema in-memory y la carga de datos de ejemplo.
using (var ambito = app.Services.CreateScope())
{
    var bd = ambito.ServiceProvider.GetRequiredService<ContextoBd>();
    bd.Database.EnsureCreated();
}

app.Run();

public partial class Program { }
