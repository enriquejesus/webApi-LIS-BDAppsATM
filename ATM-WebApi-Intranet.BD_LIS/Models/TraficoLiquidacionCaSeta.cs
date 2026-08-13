using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoLiquidacionCaSeta
{
    public int IdArea { get; set; }

    public int NoLiquidacion { get; set; }

    public int Consecutivo { get; set; }

    public int? IdProveedor { get; set; }

    public int? IdCaseta { get; set; }

    public int? NoViaje { get; set; }

    public int? NoEjes { get; set; }

    public decimal? MontoCaseta { get; set; }

    public string? Paso { get; set; }

    public decimal? MontoIave { get; set; }

    public int? TipoPago { get; set; }

    public int? IdAreaviaje { get; set; }

    public int? Autorizado { get; set; }

    public string? NombreCaseta { get; set; }

    public int? IdAreaPreliq { get; set; }

    public int? NoPreliq { get; set; }

    public virtual TraficoProveedorCasetum? IdProveedorNavigation { get; set; }

    public virtual TraficoLiquidacion TraficoLiquidacion { get; set; } = null!;

    public virtual TraficoViaje? TraficoViaje { get; set; }
}
