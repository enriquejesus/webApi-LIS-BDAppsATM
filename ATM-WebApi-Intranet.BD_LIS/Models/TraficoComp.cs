using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoComp
{
    public int IdComp { get; set; }

    public int IdArealiq { get; set; }

    public int IdArea { get; set; }

    public string NumComp { get; set; } = null!;

    public DateTime FechaLiquidacion { get; set; }

    public int NoLiq { get; set; }

    public decimal MontoGastos { get; set; }

    public int IdPersonal { get; set; }

    public int? CantViajes { get; set; }

    public string? Comentarios { get; set; }

    public string StatusComp { get; set; } = null!;

    public string? NoPoliza { get; set; }

    public decimal MontoGastosIva { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public decimal MontoPago { get; set; }

    public DateTime? FechaPago { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public int? IdCheque { get; set; }

    public int IdAreapago { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int TipoComp { get; set; }

    public decimal MontoSueldo { get; set; }

    public decimal? MontoComp { get; set; }

    public string? NumLiqcomp { get; set; }

    public string? NumLiqrel { get; set; }

    public decimal? TipoCambioConvenido { get; set; }

    public int? IdTipoMoneda { get; set; }

    public decimal? MontoTipoCambio { get; set; }

    public int IdCompTipo { get; set; }

    public string? IdAcepto { get; set; }

    public DateTime? FechaAceptacion { get; set; }

    public string? IdCancelo { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public decimal? MontoGastosRet { get; set; }

    public decimal? SaldoLiq { get; set; }

    public virtual ICollection<GeneralCfdiRelacionado> GeneralCfdiRelacionados { get; set; } = new List<GeneralCfdiRelacionado>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual GeneralArea IdAreapagoNavigation { get; set; } = null!;

    public virtual TraficoLiquidacion TraficoLiquidacion { get; set; } = null!;

    public virtual ICollection<TraficoRenglonComp> TraficoRenglonComps { get; set; } = new List<TraficoRenglonComp>();
}
