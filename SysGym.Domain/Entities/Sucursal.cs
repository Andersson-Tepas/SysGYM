using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Entities
{
    [Table("t_sucursal")]
    public class Sucursal
    {
        [Key]
        [Column("IdSucursal")]
        public int IdSucursal { get; set; }

        [Column("Nombre")]
        [Required, StringLength(25)]
        public string Nombre { get; set; }

        [Column("Direccion")]
        [Required, StringLength(250)]
        public string Direccion { get; set; }

        [Column("Estado")]
        [Required]
        public bool Estado { get; set; }
    }
}
