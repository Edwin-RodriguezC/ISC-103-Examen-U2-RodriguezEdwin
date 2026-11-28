using System.Globalization;
using CalculadoraRpn.API.Operators;

namespace CalculadoraRpn.API.Services.Rpn
{
    public class RpnService : IRpnService
    {
        private readonly IReadOnlyList<IOperador> _operadores;

        // Búsqueda por símbolo: así el motor no necesita un switch/if por cada operador.
        private readonly Dictionary<string, IOperador> _operadoresPorSimbolo;

        // El contenedor de dependencias inyecta TODAS las implementaciones registradas de IOperador.
        public RpnService(IEnumerable<IOperador> operadores)
        {
            _operadores = operadores.ToList();
            _operadoresPorSimbolo = _operadores.ToDictionary(o => o.Simbolo);
        }

        public IReadOnlyList<IOperador> ObtenerOperadores()
        {
            return _operadores;
        }

        public ResultadoRpn Evaluar(string expresion)
        {
            var resultado = new ResultadoRpn();

            // Separa por cualquier espacio en blanco y descarta los vacíos.
            var tokens = (expresion ?? string.Empty)
                .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Length == 0)
            {
                return Invalida(resultado, "La expresión está vacía.");
            }

            var pila = new Stack<decimal>();
            int orden = 0;

            foreach (var token in tokens)
            {
                if (_operadoresPorSimbolo.TryGetValue(token, out var operador))
                {
                    // Operador: necesita dos valores en la pila.
                    if (pila.Count < 2)
                    {
                        return Invalida(resultado,
                            $"Operandos insuficientes para el operador '{token}': se requieren 2 valores y la pila tiene {pila.Count}.");
                    }

                    // El primero que sale es el operando derecho; el segundo, el izquierdo.
                    decimal derecho = pila.Pop();
                    decimal izquierdo = pila.Pop();

                    try
                    {
                        pila.Push(operador.Calcular(izquierdo, derecho));
                    }
                    catch (DivideByZeroException)
                    {
                        return Invalida(resultado,
                            $"División entre cero al evaluar '{Formato(izquierdo)} {Formato(derecho)} {token}'.");
                    }
                    catch (OverflowException)
                    {
                        return Invalida(resultado,
                            $"El resultado de '{Formato(izquierdo)} {Formato(derecho)} {token}' es demasiado grande.");
                    }
                    catch (ArithmeticException ex)
                    {
                        return Invalida(resultado, ex.Message);
                    }
                }
                else if (decimal.TryParse(token,
                             NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                             CultureInfo.InvariantCulture, out decimal numero))
                {
                    // Número (el punto siempre es el separador decimal, sin depender de la región del equipo).
                    pila.Push(numero);
                }
                else
                {
                    return Invalida(resultado, $"Token desconocido: '{token}'.");
                }

                orden++;
                resultado.Pasos.Add(new PasoRpn
                {
                    Orden = orden,
                    Token = token,
                    EstadoPila = FormatoPila(pila)
                });
            }

            // Al terminar debe quedar exactamente un valor.
            if (pila.Count != 1)
            {
                return Invalida(resultado,
                    $"Valores sobrantes en la pila: quedaron {pila.Count} valores ({FormatoPila(pila)}) y debía quedar uno.");
            }

            resultado.EsValida = true;
            resultado.Resultado = Normalizar(pila.Peek());
            return resultado;
        }

        private static ResultadoRpn Invalida(ResultadoRpn resultado, string mensaje)
        {
            resultado.EsValida = false;
            resultado.Resultado = null;
            resultado.MensajeError = mensaje;
            return resultado;
        }

        // Quita ceros a la derecha (2.50 -> 2.5) para mostrar resultados limpios.
        private static decimal Normalizar(decimal valor)
        {
            return valor / 1.000000000000000000000000000000000m;
        }

        private static string Formato(decimal valor)
        {
            return Normalizar(valor).ToString(CultureInfo.InvariantCulture);
        }

        // Pila de la base a la cima, separada por espacios. Stack<T> enumera de la cima a la base, por eso Reverse().
        private static string FormatoPila(Stack<decimal> pila)
        {
            return string.Join(" ", pila.Reverse().Select(Formato));
        }
    }
}
