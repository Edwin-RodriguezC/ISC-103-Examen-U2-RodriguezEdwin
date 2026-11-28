using System.ComponentModel.DataAnnotations;

namespace CalculadoraRpn.API.Dtos.Operaciones
{
    /// <summary>Entrada de POST /evaluar.</summary>
    public class EvaluarDto
    {
        [Display(Name = "Expresión")]
        [Required(ErrorMessage = "La {0} es obligatoria.")]
        [StringLength(200, ErrorMessage = "La {0} no puede tener más de {1} caracteres.")]
        public string Expresion { get; set; } = string.Empty;
    }
}
