using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services.Rpn
{
    public interface IRpnService
    {
        /// <summary>Evalúa una expresión en notación polaca inversa. Nunca lanza excepciones por expresiones inválidas.</summary>
        ResultadoRpn Evaluar(string expresion);

        /// <summary>Devuelve los operadores soportados.</summary>
        IReadOnlyList<IOperador> ObtenerOperadores();
    }
}
