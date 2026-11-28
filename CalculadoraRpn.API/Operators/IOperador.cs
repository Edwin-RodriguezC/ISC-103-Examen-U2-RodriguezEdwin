namespace CalculadoraRpn.API.Operators
{
    /// <summary>
    /// Contrato común de todos los operadores. El motor RPN solo conoce esta interfaz,
    /// nunca las clases concretas (polimorfismo).
    /// </summary>
    public interface IOperador
    {
        /// <summary>Símbolo con el que se escribe el operador en la expresión (+, -, *, /, ^).</summary>
        string Simbolo { get; }

        /// <summary>Nombre legible del operador (Suma, Resta, ...).</summary>
        string Nombre { get; }

        /// <summary>Aplica la operación: izquierdo operador derecho.</summary>
        decimal Calcular(decimal izquierdo, decimal derecho);

        /// <summary>Devuelve una descripción del operador.</summary>
        string ObtenerDescripcion();
    }
}
