using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Entities
{
    [Table("t_rol")]
    public class Rol
    {
            [Key]
            [Column("IdRol")]
            public int IdRol { get; set; }

            [Column("Nombre")]
            [Required, StringLength(25)]
            public string Nombre { get; set; }

            [Column("Estado")]
            [Required]
            public bool Estado { get; set; }
    }
}
