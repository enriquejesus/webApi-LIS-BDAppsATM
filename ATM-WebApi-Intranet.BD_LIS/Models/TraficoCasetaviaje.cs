using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCasetaviaje
{
    public int IdCasetaviaje { get; set; }

    public int? IdCasetafact { get; set; }

    public int IdArea { get; set; }

    public int? NoLiquidacion { get; set; }

    public int NoViaje { get; set; }

    public int? IdCaseta { get; set; }

    public string NoTarjetaLlave { get; set; } = null!;

    public int NoEjes { get; set; }

    public decimal MontoCaseta { get; set; }

    public string Confirmacion { get; set; } = null!;

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int? IdProveedor { get; set; }

    public string? Paso { get; set; }

    public string? Archivoconciliacion { get; set; }

    public int IdRuta { get; set; }

    public virtual TraficoCasetum? IdCasetaNavigation { get; set; }

    public virtual TraficoCasetaFact? IdCasetafactNavigation { get; set; }

    public virtual ICollection<TraficoArchivocaseta> TraficoArchivocaseta { get; set; } = new List<TraficoArchivocaseta>();

    public virtual TraficoLiquidacion? TraficoLiquidacion { get; set; }
}
