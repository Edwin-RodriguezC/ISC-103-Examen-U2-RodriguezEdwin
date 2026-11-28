namespace CalculadoraRpn.API.Dtos.Operaciones
{
    /// <summary>Salida del detalle: la operación con sus pasos.</summary>
    public class OperacionDetalleDto : OperacionDto
    {
        public List<PasoDto> Pasos { get; set; } = new();
    }
}
