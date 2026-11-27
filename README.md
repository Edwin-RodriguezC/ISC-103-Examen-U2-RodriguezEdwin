# ISC-103 – Examen Unidad II – API de calculadora RPN

Nombre: Edwin Ezequiel Rodríguez Carbajal
Numero de cuenta: 20262100024
Asignatura: Programación Orientada a Objetos (ISC-103) CUROC 2026

Estructura y Definicion 

Controllers: CalculadoraController con los endpoints.
Services: Rpn para el cálculo y Operaciones para el historial.
Operators: IOperador, OperadorBase y las operaciones (Suma, Resta, Multiplicacion, Division, Potencia).
Entities: BaseEntity, OperacionEntity y PasoEntity.
Dtos: ResponseDto, EvaluarDto, OperacionDto, OperacionDetalleDto, PasoDto y OperadorDto.
Mappers: OperacionMapper y OperadorMapper.
Database y Migrations: CalculadoraDbContext y migraciones de EF Core.

Rutas (base /api/calculadora)

POST /evaluar: evalúa y guarda la expresión { "expresion": "3 4 +" } (200 o 400).
GET /operaciones: devuelve el historial de la más reciente a la más antigua (200).
GET /operaciones/{id}: muestra una operación con sus pasos usando su Guid (200 o 404).
DELETE /operaciones/{id}: borra una operación y sus pasos por su Guid (200 o 404).
GET /operadores: lista los operadores disponibles con símbolo, nombre y descripción (200).

Cómo ejecutarla

Requiere .NET 10 SDK y dotnet-ef (si es la primera vez, instálalo con dotnet tool install global dotnet ef).

cd CalculadoraRpn.API
dotnet restore
dotnet ef database update
dotnet run

Si no existe la carpeta Migrations, corre antes dotnet ef migrations add InitialCreate

La API corre en http://localhost:5200 y se puede probar en Scalar