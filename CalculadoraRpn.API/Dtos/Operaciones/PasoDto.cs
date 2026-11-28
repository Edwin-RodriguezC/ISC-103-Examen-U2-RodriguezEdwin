namespace CalculadoraRpn.API.Dtos.Operaciones
{
    public class PasoDto
    {
        public int Orden { get; set; }

        public string Token { get; set; } = string.Empty;

        public string EstadoPila { get; set; } = string.Empty;
    }
}
