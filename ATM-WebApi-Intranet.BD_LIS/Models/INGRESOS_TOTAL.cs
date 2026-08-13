using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ATM_WebApi_Intranet.BD_LIS.Models
{
    [Table("INGRESOS_TOTAL")]
    public partial class IngresoTotal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int Year { get; set; }

        [Required]
        public int Mes { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")] // Especifica precisión para dinero
        public decimal Importe { get; set; }
    }
}
