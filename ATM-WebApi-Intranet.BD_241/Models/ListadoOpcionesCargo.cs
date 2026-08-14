using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ATM_WebApi_Intranet.BD_241.Models
{
    [Table("ListadoOpcionesCargo")]
    public class ListadoOpcionesCargo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [Column("descripcion_opcion")]
        [MaxLength(255)]
        public string DescripcionOpcion { get; set; } = string.Empty;

        // Campos opcionales para auditoría
        [Column("fecha_creacion")]
        public DateTime? FechaCreacion { get; set; }

        [Column("fecha_actualizacion")]
        public DateTime? FechaActualizacion { get; set; }

        [Column("activo")]
        public bool Activo { get; set; } = true;
    }
}
