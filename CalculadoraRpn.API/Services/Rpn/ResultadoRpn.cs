namespace CalculadoraRpn.API.Services.Rpn
{
    //Resultado de evaluar una expresión RPN válida o inválida
    public class ResultadoRpn
    {
        public bool EsValida { get; set; }

        public decimal? Resultado { get; set; }

        public string? MensajeError { get; set; }

        public List<PasoRpn> Pasos { get; set; } = new();
    }
}
