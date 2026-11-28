namespace CalculadoraRpn.API.Dtos.Operaciones
{
    // Muestra el Resultado detallado
    public class OperacionDetalleDto : OperacionDto
    {
        public List<PasoDto> Pasos { get; set; } = new();
    }
}
