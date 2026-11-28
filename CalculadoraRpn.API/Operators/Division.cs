namespace CalculadoraRpn.API.Operators
{
    public class Division : OperadorBase
    {
        public Division() : base("/", "División")
        {
        }

        public override decimal Calcular(decimal izquierdo, decimal derecho)
        {
            // El divisor (operando derecho) no puede ser cero.
            if (derecho == 0m)
            {
                throw new DivideByZeroException("No se puede dividir entre cero.");
            }

            return izquierdo / derecho;
        }

        public override string ObtenerDescripcion()
        {
            return $"{Nombre} ({Simbolo}): divide el primer número entre el segundo; el divisor no puede ser cero.";
        }
    }
}
