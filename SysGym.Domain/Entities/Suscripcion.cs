using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Entities
{
    [Table("t_suscripcion")]
    public class Suscripcion
    {
        [Key]
        [Column("IdSuscripcion")]
        public int IdSuscripcion { get; set; }

        [Column("IdUsuario")]
        [Required]
        public int IdUsuario { get; set; }

        [Column("IdPlan")]
        [Required]
        public int IdPlan { get; set; }

        [Column("IdCliente")]
        [Required]
        public int IdCliente { get; set; }

        [Column("FechaInicio")]
        [Required]
        public DateTime FechaInicio { get; set; }

        [Column("FechaFin")]
        [Required]
        public DateTime FechaFin { get; set; }

        [Column("Estado")]
        [Required]
        public bool Estado { get; set; }

        [Column("Renovar")]
        [Required]
        public bool Renovar { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario Usuario { get; set; }

        [ForeignKey("IdPlan")]
        public PlanMembresia PlanMembresia { get; set; }

        [ForeignKey("IdCliente")]
        public Cliente Cliente { get; set; }

        public ICollection<Pago>? Pagos { get; set; }
        public ICollection<Congelacion>? Congelaciones { get; set; }
    }
}
