using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalEntrega
{
    public int IdEntrega { get; set; }

    public int IdArea { get; set; }

    public string NumEntrega { get; set; } = null!;

    public DateTime? FechaEntrega { get; set; }

    public int IdOperador { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int TipoEntrega { get; set; }

    public decimal MontoEntrega { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal TipoCambio { get; set; }

    public decimal MontoComprobado { get; set; }

    public DateTime FechaUltimacomp { get; set; }

    public decimal MontoUltimacomp { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaUltmodif { get; set; }

    public int? NoLiquidacion { get; set; }

    public int? IdAreaLiq { get; set; }

    public string? StatusEntrega { get; set; }

    public int? ModuloPago { get; set; }

    public DateTime? FechaPago { get; set; }

    public string? ReferenciaPago { get; set; }

    public int? IdCheque { get; set; }

    public int? IdAreapago { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario? IdModificoNavigation { get; set; }

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;

    public virtual ICollection<TlocalGasto> TlocalGastos { get; set; } = new List<TlocalGasto>();

    public virtual TraficoLiquidacion? TraficoLiquidacion { get; set; }
}
