namespace CalculadoraRpn.API.Services.Rpn
{
    // el token procesado y cómo quedó la pila
    public class PasoRpn
    {
        public int Orden { get; set; }

        public string Token { get; set; } = string.Empty;

        //Contenido de la pila 
        public string EstadoPila { get; set; } = string.Empty;
    }
}
