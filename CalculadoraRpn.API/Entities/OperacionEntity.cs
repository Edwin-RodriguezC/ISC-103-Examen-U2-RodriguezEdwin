using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalculadoraRpn.API.Entities
{
    //Muestra Una evaluación realizada válida o inválida
    [Table("operaciones")]
    public class OperacionEntity : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        [Column("expresion")]
        public string Expresion { get; set; } = string.Empty;

        [Column("resultado")]
        public decimal? Resultado { get; set; }

        [Column("es_valida")]
        public bool EsValida { get; set; }

        [Column("mensaje_error")]
        public string? MensajeError { get; set; }

        
        public virtual ICollection<PasoEntity> Pasos { get; set; } = new List<PasoEntity>();
    }
}
