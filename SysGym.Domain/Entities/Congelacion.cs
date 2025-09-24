using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Entities
{
    [Table("t_congelacion")]
    public class Congelacion
    {
        [Key]
        [Column("IdCongelacion")]
        public int IdCongelacion { get; set; }

        [Column("IdSuscripcion")]
        [Required]
        public int IdSuscripcion { get; set; }

        [Column("FechaInicio")]
        [Required]
        public DateTime FechaInicio { get; set; }

        [Column("FechaFin")]
        [Required]
        public DateTime FechaFin { get; set; }

        [Column("Estado")]
        [Required]
        public bool Estado { get; set; }

        [ForeignKey("IdSuscripcion")]
        public Suscripcion Suscripcion { get; set; }
    }
}
