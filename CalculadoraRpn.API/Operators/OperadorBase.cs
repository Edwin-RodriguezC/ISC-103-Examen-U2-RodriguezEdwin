namespace CalculadoraRpn.API.Operators
{
    /// <summary>
    /// Clase abstracta que concentra lo común de los operadores: símbolo, nombre y descripción.
    /// Cada clase derivada solo debe implementar el cálculo.
    /// </summary>
    public abstract class OperadorBase : IOperador
    {
        public string Simbolo { get; }

        public string Nombre { get; }

        protected OperadorBase(string simbolo, string nombre)
        {
            Simbolo = simbolo;
            Nombre = nombre;
        }

        /// <summary>Cada operador define cómo calcula (método abstracto).</summary>
        public abstract decimal Calcular(decimal izquierdo, decimal derecho);

        /// <summary>Descripción predeterminada; las clases derivadas pueden sobrescribirla.</summary>
        public virtual string ObtenerDescripcion()
        {
            return $"{Nombre} ({Simbolo}): aplica la operación a dos números.";
        }
    }
}
