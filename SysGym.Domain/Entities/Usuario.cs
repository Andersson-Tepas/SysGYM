using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Entities
{
    [Table("t_usuario")]
    public class Usuario
    {
        [Key]
        [Column("IdUsuario")]
        public int IdUsuario { get; set; }

        [Column("IdRol")]
        [Required]
        public int IdRol { get; set; }

        [Column("Nombre")]
        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Column("CorreoE")]
        [Required, StringLength(250)]
        public string CorreoE { get; set; } = string.Empty;

        [Column("Contrasenia")]
        [Required, StringLength(90)]
        public string Contrasenia { get; set; } = string.Empty;

        [Column("Activo")]
        [Required]
        public bool Activo { get; set; }

        [Column("Estado")]
        [Required]
        public bool Estado { get; set; }

        [ForeignKey("IdRol")]
        public Rol Rol { get; set; }

        public ICollection<Suscripcion>? Suscripciones { get; set; }
    }
}
