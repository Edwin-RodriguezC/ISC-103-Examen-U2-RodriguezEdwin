using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Operators;
using CalculadoraRpn.API.Services.Operaciones;
using CalculadoraRpn.API.Services.Rpn;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();

// Base de datos: SQLite con la cadena "CalculadoraConnection" definida en appsettings.json.
builder.Services.AddDbContext<CalculadoraDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("CalculadoraConnection")));

// Operadores: sin estado, se crean una sola vez (Singleton). Para agregar uno nuevo basta registrarlo aquí.
builder.Services.AddSingleton<IOperador, Suma>();
builder.Services.AddSingleton<IOperador, Resta>();
builder.Services.AddSingleton<IOperador, Multiplicacion>();
builder.Services.AddSingleton<IOperador, Division>();
builder.Services.AddSingleton<IOperador, Potencia>();

// Ciclo de vida de IRpnService: Singleton.
// Justificación: no guarda estado entre llamadas (la pila es una variable local de cada evaluación),
// por lo que es seguro compartir una única instancia entre solicitudes y evita crear objetos innecesarios.
builder.Services.AddSingleton<IRpnService, RpnService>();

// Ciclo de vida de IOperacionService: Scoped (una instancia por solicitud).
// Justificación: depende de CalculadoraDbContext, que es Scoped; un servicio Singleton no puede usarlo.
builder.Services.AddScoped<IOperacionService, OperacionService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();
app.Run();
