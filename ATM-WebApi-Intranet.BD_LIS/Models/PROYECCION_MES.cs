using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ATM_WebApi_Intranet.BD_LIS.Models
{
    [Table("PROYECCION_MES")]
    public partial class ProyeccionMes
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int Year { get; set; }

        [Required]
        public int Mes { get; set; }

        [Required]
        public int IdCliente { get; set; }

        [Required]
        public int NoViajeProyectado { get; set; }

        [Required]
        public int NoEquipoProyectado { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")] // Especifica precisión para dinero
        public decimal ImporteProyectado { get; set; }

        [Required]
        public int ViajesProgramados { get; set; }

        // 🔗 (Opcional pero muy recomendado) Propiedad de navegación hacia el Cliente
        // [ForeignKey(nameof(IdCliente))]
        // public virtual Cliente Cliente { get; set; }
    }
}
