namespace CalculadoraRpn.API.Services.Rpn
{
    /// <summary>Un paso de la evaluación: el token procesado y cómo quedó la pila.</summary>
    public class PasoRpn
    {
        public int Orden { get; set; }

        public string Token { get; set; } = string.Empty;

        /// <summary>Contenido de la pila (de la base a la cima) después de procesar el token.</summary>
        public string EstadoPila { get; set; } = string.Empty;
    }
}
