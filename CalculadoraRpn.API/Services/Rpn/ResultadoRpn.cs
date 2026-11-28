namespace CalculadoraRpn.API.Services.Rpn
{
    /// <summary>Resultado de evaluar una expresión RPN (válida o inválida).</summary>
    public class ResultadoRpn
    {
        public bool EsValida { get; set; }

        public decimal? Resultado { get; set; }

        public string? MensajeError { get; set; }

        public List<PasoRpn> Pasos { get; set; } = new();
    }
}
