using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoReclasificacionGtoDet
{
    public int IdCheque { get; set; }

    public byte TipoReclasificacion { get; set; }

    public int Consecutivo { get; set; }

    public int IdConcepto { get; set; }

    public int IdArea { get; set; }

    public int NoLiquidacion { get; set; }

    public decimal? Monto { get; set; }

    public virtual BancoReclasificacionGto BancoReclasificacionGto { get; set; } = null!;

    public virtual BancoConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual TraficoLiquidacion TraficoLiquidacion { get; set; } = null!;
}
