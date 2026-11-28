namespace CalculadoraRpn.API.Operators
{
    public class Potencia : OperadorBase
    {
        public Potencia() : base("^", "Potencia")
        {
        }

        public override decimal Calcular(decimal izquierdo, decimal derecho)
        {
            // Exponente entero: se calcula con decimal (exponenciación por cuadrados) para no perder precisión.
            if (derecho == decimal.Truncate(derecho))
            {
                if (Math.Abs(derecho) > int.MaxValue)
                {
                    throw new OverflowException("El exponente es demasiado grande.");
                }

                return PotenciaEntera(izquierdo, (int)derecho);
            }

            // Exponente decimal (ej. 2 0.5): decimal no tiene Pow, se usa double y se convierte.
            double resultado = Math.Pow((double)izquierdo, (double)derecho);
            if (double.IsNaN(resultado) || double.IsInfinity(resultado))
            {
                throw new ArithmeticException("La potencia no está definida para esos valores.");
            }

            return (decimal)resultado;
        }

        public override string ObtenerDescripcion()
        {
            return $"{Nombre} ({Simbolo}): eleva el primer número (base) al segundo (exponente).";
        }

        private static decimal PotenciaEntera(decimal baseNumero, int exponente)
        {
            if (exponente < 0)
            {
                // 0 elevado a un exponente negativo equivale a dividir entre cero.
                if (baseNumero == 0m)
                {
                    throw new DivideByZeroException("No se puede elevar cero a un exponente negativo.");
                }

                return 1m / PotenciaEntera(baseNumero, -exponente);
            }

            decimal resultado = 1m;
            decimal factor = baseNumero;
            int e = exponente;

            while (e > 0)
            {
                if ((e & 1) == 1)
                {
                    resultado *= factor;
                }

                e >>= 1;
                if (e > 0)
                {
                    factor *= factor;
                }
            }

            return resultado;
        }
    }
}
