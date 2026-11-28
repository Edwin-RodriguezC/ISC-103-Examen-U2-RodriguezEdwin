using System.ComponentModel.DataAnnotations;

namespace CalculadoraRpn.API.Dtos.Operaciones
{
    //Entrada del Post
    public class EvaluarDto
    {
        [Display(Name = "Expresión")]
        [Required(ErrorMessage = "La {0} es obligatoria.")]
        [StringLength(200, ErrorMessage = "La {0} no puede tener más de {1} caracteres.")]
        public string Expresion { get; set; } = string.Empty;
    }
}
