using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoArchivoCasetasSegmentado
{
    public int IdSegmentacion { get; set; }

    public string? NombreArchivo { get; set; }

    public int? IdIva { get; set; }

    public decimal? MontoSegmentacion { get; set; }

    public DateTime? FechaSegmentacion { get; set; }

    public string? IdUsuario { get; set; }

    public virtual ICollection<TraficoArchivocaseta> TraficoArchivocaseta { get; set; } = new List<TraficoArchivocaseta>();

    public virtual ICollection<TraficoFacturaIave> TraficoFacturaIaves { get; set; } = new List<TraficoFacturaIave>();
}
