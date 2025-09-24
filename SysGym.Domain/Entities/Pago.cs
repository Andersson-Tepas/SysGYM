using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Entities
{
    [Table("t_pago")]
    public class Pago
    {
        [Key]
        [Column("IdPago")]
        public int IdPago { get; set; }

        [Column("IdSuscripcion")]
        [Required]
        public int IdSuscripcion { get; set; }

        [Column("Monto")]
        [Required]
        public decimal Monto { get; set; }

        [Column("MetodoPago")]
        [Required, StringLength(50)]
        public string MetodoPago { get; set; }

        [Column("Referencia")]
        [StringLength(50)]
        public string? Referencia { get; set; }

        [Column("FechaPago")]
        [Required]
        public DateTime FechaPago { get; set; }

        [Column("Estado")]
        [Required]
        public bool Estado { get; set; }

        [ForeignKey("IdSuscripcion")]
        public Suscripcion Suscripcion { get; set; }
    }
}
