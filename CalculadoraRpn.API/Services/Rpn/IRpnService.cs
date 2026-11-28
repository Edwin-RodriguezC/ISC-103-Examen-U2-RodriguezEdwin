using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services.Rpn
{
    public interface IRpnService
    {
        //Evalúa una expresión en notación polaca inversa
        ResultadoRpn Evaluar(string expresion);

        IReadOnlyList<IOperador> ObtenerOperadores();
    }
}
