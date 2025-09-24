using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Entities
{
    [Table("t_planmembresia")]
    public class PlanMembresia
    {
        [Key]
        [Column("IdPlan")]
        public int IdPlan { get; set; }

        [Column("Nombre")]
        [Required, StringLength(50)]
        public string Nombre { get; set; }

        [Column("DuracionDias")]
        [Required]
        public byte DuracionDias { get; set; }

        [Column("Precio")]
        [Required]
        public decimal Precio { get; set; }

        [Column("Acceso24h")]
        [Required]
        public bool Acceso24h { get; set; }

        [Column("Estado")]
        [Required]
        public bool Estado { get; set; }
    }
}
