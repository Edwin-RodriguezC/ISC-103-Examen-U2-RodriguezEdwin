namespace CalculadoraRpn.API.Operators
{
    
    // Clase base para los operadores define el símbolo, el nombre y la descripción
   
    public abstract class OperadorBase : IOperador
    {
        public string Simbolo { get; }

        public string Nombre { get; }

        protected OperadorBase(string simbolo, string nombre)
        {
            Simbolo = simbolo;
            Nombre = nombre;
        }

        //Cada operador define cómo calcula.
        public abstract decimal Calcular(decimal izquierdo, decimal derecho);

        
        public virtual string ObtenerDescripcion()
        {
            return $"{Nombre} ({Simbolo}): aplica la operación a dos números.";
        }
    }
}
