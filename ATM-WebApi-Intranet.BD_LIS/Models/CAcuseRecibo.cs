using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CAcuseRecibo
{
    public int IdRecibo { get; set; }

    public int NumRecibo { get; set; }

    public int IdArea { get; set; }

    public int NoOperador { get; set; }

    public int TipoRecibo { get; set; }

    public int? IdAreaDoc { get; set; }

    public int? NoDoc { get; set; }

    public int? IdCuenta { get; set; }

    public int IdCaja { get; set; }

    public DateTime FechaRecibo { get; set; }

    public DateTime FechaIngreso { get; set; }

    public DateTime? FechaDeposito { get; set; }

    public DateTime? FRealDeposito { get; set; }

    public decimal? MontoOriginal { get; set; }

    public decimal? MontoRecibo { get; set; }

    public string? DescConcepto { get; set; }

    public string IdIngreso { get; set; } = null!;

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public string? Idcr7 { get; set; }

    public string? Idcr8 { get; set; }

    public string? Grupos { get; set; }

    public string? Observaciones { get; set; }

    public string? PagoParcial { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public int? IdConceptoregimen { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int? IdPolizaReposicion { get; set; }

    public int IdCentrocosto { get; set; }

    public DateTime? FechaReposicion { get; set; }

    public int? IdAreapago { get; set; }

    public int? IdCheque { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public int IntegrarAcuse { get; set; }

    public bool PolizaPagada { get; set; }

    public string? TipoLiquidacion { get; set; }

    public string? NumPoliza { get; set; }

    public int? IdCentrocostoPersonal { get; set; }

    public int? IdCentrocostoTipoOperacion { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public int? IdCentrocostoLibre { get; set; }

    public virtual CCaja IdCajaNavigation { get; set; } = null!;

    public virtual ContCentrocosto1 IdCentrocostoNavigation { get; set; } = null!;

    public virtual CConceptoregiman? IdConceptoregimenNavigation { get; set; }
}
