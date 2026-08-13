using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoDeposito
{
    public int IdDeposito { get; set; }

    public int IdArea { get; set; }

    public DateTime FechaDeposito { get; set; }

    public string NumDeposito { get; set; } = null!;

    public int IdCliente { get; set; }

    public decimal MontoDeposito { get; set; }

    public string? ReferenciaDeposito { get; set; }

    public decimal MontoSaldo { get; set; }

    public string StatusDeposito { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int? IdBanco { get; set; }

    public decimal MontoAjuste { get; set; }

    public int IdMonedaBase { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? IdMovimiento { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public decimal MontoComision { get; set; }

    public decimal MontoSaldoComision { get; set; }

    public decimal MontoSaldoFactoraje { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual ICollection<TraficoRenglonMovimiento> TraficoRenglonMovimientos { get; set; } = new List<TraficoRenglonMovimiento>();
}
