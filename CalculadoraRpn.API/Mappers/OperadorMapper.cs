using CalculadoraRpn.API.Dtos.Operadores;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Mappers
{
    public static class OperadorMapper
    {
        public static OperadorDto OperadorToDto(IOperador operador)
        {
            return new OperadorDto
            {
                Simbolo = operador.Simbolo,
                Nombre = operador.Nombre,
                // Polimorfismo: cada operador devuelve su propia descripción.
                Descripcion = operador.ObtenerDescripcion()
            };
        }

        public static List<OperadorDto> ListOperadoresToListDto(IEnumerable<IOperador> operadores)
        {
            return operadores.Select(OperadorToDto).ToList();
        }
    }
}
