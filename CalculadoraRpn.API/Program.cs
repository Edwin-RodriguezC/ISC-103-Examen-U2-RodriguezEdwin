using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Dtos.Common;
using CalculadoraRpn.API.Operators;
using CalculadoraRpn.API.Services.Operaciones;
using CalculadoraRpn.API.Services.Rpn;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

// [ApiController] valida el cuerpo automáticamente (DataAnnotations) y responde 400.
// Se personaliza solo el formato de esa respuesta para que también use ResponseDto<T>.
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errores = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            return new BadRequestObjectResult(new ResponseDto<object>
            {
                Status = false,
                Message = errores.Count > 0
                    ? string.Join(" ", errores)
                    : "El cuerpo de la solicitud no es válido."
            });
        };
    });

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
