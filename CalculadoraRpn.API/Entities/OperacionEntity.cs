using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalculadoraRpn.API.Entities
{
    /// <summary>Una evaluación realizada (válida o inválida) con sus pasos.</summary>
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

        // Relación 1:N - una operación tiene muchos pasos.
        public virtual ICollection<PasoEntity> Pasos { get; set; } = new List<PasoEntity>();
    }
}
