# ISC-103 – Examen Unidad II – API de calculadora RPN

**Nombre:** _(escriba su nombre completo)_
**Número de cuenta:** _(escriba su número de cuenta)_
**Asignatura:** Programación Orientada a Objetos (ISC-103) · UNAH-CUROC · PACIII-2026

API REST en C# (.NET 10) que evalúa expresiones en **notación polaca inversa (RPN)** y guarda un historial
de cada evaluación (válida o inválida) con su paso a paso, usando Entity Framework Core y SQLite.

## Estructura

```
CalculadoraRpn.API/
├── Controllers/   CalculadoraController
├── Services/      Rpn (motor de cálculo) y Operaciones (guardar/consultar historial)
├── Operators/     IOperador, OperadorBase, Suma, Resta, Multiplicacion, Division, Potencia
├── Entities/      BaseEntity, OperacionEntity, PasoEntity
├── Dtos/          ResponseDto<T>, EvaluarDto, OperacionDto, OperacionDetalleDto, PasoDto, OperadorDto
├── Mappers/       OperacionMapper, OperadorMapper
├── Database/      CalculadoraDbContext
└── Migrations/    Migraciones de EF Core
```

## Rutas (base: `/api/calculadora`)

| Verbo  | Ruta                     | Descripción                                                                 | Códigos |
|--------|--------------------------|-----------------------------------------------------------------------------|---------|
| POST   | `/evaluar`               | Evalúa y guarda la expresión. Cuerpo: `{ "expresion": "3 4 +" }`             | 200, 400 |
| GET    | `/operaciones`           | Historial, de la más reciente a la más antigua                              | 200 |
| GET    | `/operaciones/{id}`      | Una operación con sus pasos (`id` es Guid)                                  | 200, 404 |
| DELETE | `/operaciones/{id}`      | Elimina una operación y sus pasos (`id` es Guid)                            | 200, 404 |
| GET    | `/operadores`            | Operadores soportados (símbolo, nombre y descripción)                       | 200 |

Todas las respuestas usan el formato `{ "status": bool, "message": string, "data": ... }`.

Operadores soportados: `+`, `-`, `*`, `/`, `^`. Los valores y operadores se separan con un espacio (ej. `5 1 2 + 4 * + 3 -` = 14).

## Cómo ejecutarla

Requisitos: SDK de .NET 10 y la herramienta `dotnet-ef`.

```bash
dotnet tool install --global dotnet-ef      # solo la primera vez
cd CalculadoraRpn.API
dotnet restore
```

### Aplicar la migración (crea la base de datos SQLite)

```bash
dotnet ef migrations add InitialCreate      # solo si la carpeta Migrations aún no existe
dotnet ef database update                   # crea Calculadora.db con las tablas
```

La cadena de conexión está en `appsettings.json` (`ConnectionStrings:CalculadoraConnection`).
El archivo `.db` no se sube al repositorio (`.gitignore`).

### Ejecutar

```bash
dotnet run
```

La API queda en `http://localhost:5200`. La documentación interactiva (Scalar) está en
`http://localhost:5200/scalar/v1` (solo en entorno Development).
