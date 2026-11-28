using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalculadoraRpn.API.Entities
{
    /// <summary>Un token procesado y el estado de la pila después de procesarlo.</summary>
    [Table("pasos")]
    public class PasoEntity : BaseEntity
    {
        [Column("orden")]
        public int Orden { get; set; }

        [Required]
        [Column("token")]
        public string Token { get; set; } = string.Empty;

        [Column("estado_pila")]
        public string EstadoPila { get; set; } = string.Empty;

        // Llave foránea y propiedad de navegación hacia la operación.
        [Column("operacion_id")]
        public Guid OperacionId { get; set; }

        [ForeignKey(nameof(OperacionId))]
        public virtual OperacionEntity? Operacion { get; set; }
    }
}
