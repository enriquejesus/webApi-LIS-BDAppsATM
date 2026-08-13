using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ATM_WebApi_Intranet.BD_LIS.Models
{
    [Table("TIEMPOS_REALES_RUTA")]
    public partial class TiemposRealesRuta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int IdRuta { get; set; }

        [Required]
        [Column("T1-Inferior")]
        public decimal T1_Inferior { get; set; }

        [Required]
        [Column("T1-Superior")]
        public decimal T1_Superior { get; set; }

        [Required]
        [Column("T2-Inferior")]
        public decimal T2_Inferior { get; set; }

        [Required]
        [Column("T2-Superior")]
        public decimal T2_Superior { get; set; }

        [Required]
        [Column("T3-Inferior")]
        public decimal T3_Inferior { get; set; }

        [Required]
        [Column("T3-Superior")]
        public decimal T3_Superior { get; set; }

        [Required]
        [Column("T4-Inferior")]
        public decimal T4_Inferior { get; set; }

        [Required]
        [Column("T4-Superior")]
        public decimal T4_Superior { get; set; }

        [Required]
        [Column("T5-Inferior")]
        public decimal T5_Inferior { get; set; }

        [Required]
        [Column("T5-Superior")]
        public decimal T5_Superior { get; set; }

        [Required]
        [Column("T6-Inferior")]
        public decimal T6_Inferior { get; set; }

        [Required]
        [Column("T6-Superior")]
        public decimal T6_Superior { get; set; }

        [Required]
        [Column("T7-Inferior")]
        public decimal T7_Inferior { get; set; }

        [Required]
        [Column("T7-Superior")]
        public decimal T7_Superior { get; set; }

        [Required]
        [Column("T8-Inferior")]
        public decimal T8_Inferior { get; set; }

        [Required]
        [Column("T8-Superior")]
        public decimal T8_Superior { get; set; }

        [Required]
        public decimal TiempoTotal { get; set; }
    }
}
