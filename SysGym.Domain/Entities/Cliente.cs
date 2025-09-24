using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Entities
{
    [Table("t_cliente")]
    public class Cliente
    {
        [Key]
        [Column("IdCliente")]
        public int IdCliente { get; set; }

        [Column("Nombre")]
        [Required, StringLength(150)]
        public string Nombre { get; set; }

        [Column("Apellido")]
        [Required, StringLength(150)]
        public string Apellido { get; set; }

        [Column("DUI")]
        [Required, StringLength(100)]
        public string DUI { get; set; }

        [Column("CorreoE")]
        [Required, StringLength(250)]
        public string CorreoE { get; set; }

        [Column("Telefono")]
        [Required, StringLength(250)]
        public string Telefono { get; set; }

        [Column("FechaRegistro")]
        [Required]
        public DateTime FechaRegistro { get; set; }

        [Column("Estado")]
        [Required]
        public bool Estado { get; set; }
    }
}
