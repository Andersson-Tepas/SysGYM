using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysGym.Domain.Entities
{
    [Table("t_acceso")]
    public class Acceso
    {
        [Key]
        [Column("IdAcceso")]
        public int IdAcceso { get; set; }

        [Column("IdCliente")]
        [Required]
        public int IdCliente { get; set; }

        [Column("IdSucursal")]
        [Required]
        public int IdSucursal { get; set; }

        [Column("FechaEntrada")]
        [Required]
        public DateTime FechaEntrada { get; set; }

        [Column("FechaSalida")]
        public DateTime? FechaSalida { get; set; }

        [Column("Fuente")]
        [Required, StringLength(10)]
        public string Fuente { get; set; } = string.Empty; // QR, PIN, RFID

        [Column("Estado")]
        [Required]
        public bool Estado { get; set; }

        [ForeignKey("IdCliente")]
        public Cliente Cliente { get; set; }

        [ForeignKey("IdSucursal")]
        public Sucursal Sucursal { get; set; }
    }
}
