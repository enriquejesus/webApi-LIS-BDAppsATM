using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonMovimiento
{
    public int IdArea { get; set; }

    public int IdMovimiento { get; set; }

    public int Consecutivo { get; set; }

    public int NoGuia { get; set; }

    public int IdDeposito { get; set; }

    public decimal Monto { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int IdMonedaBase { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public int? IdMovimientoDep { get; set; }

    public int? IdMonedaBaseDep { get; set; }

    public int? IdTipoMonedaDep { get; set; }

    public decimal? MontoTipoCambioDep { get; set; }

    public decimal MontoFact { get; set; }

    public int IdTipoMonedaMov { get; set; }

    public decimal MontoAjuste { get; set; }

    public decimal MontoTipoCambioDep2 { get; set; }

    public decimal MontoTipoCambioFact2 { get; set; }

    public int IdTipoMonedaMonto { get; set; }

    public decimal MontoTipoCambioAjuste { get; set; }

    public decimal MontoGuiafiscal { get; set; }

    public decimal MontoDepfiscal { get; set; }

    public decimal MontoAjustefiscal { get; set; }

    public decimal? MontoAjustecont { get; set; }

    public string? NoPolizaDlls { get; set; }

    public DateTime? FechaContabilizadoDlls { get; set; }

    public decimal MontoFactoraje { get; set; }

    public decimal MontoComisionFactoraje { get; set; }

    public int IdNcargo { get; set; }

    public string NumGuiaNcargo { get; set; } = null!;

    public decimal? TipoCambioConversion { get; set; }

    public virtual TraficoDeposito IdDepositoNavigation { get; set; } = null!;

    public virtual TraficoMovimiento IdMovimientoNavigation { get; set; } = null!;

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;
}
