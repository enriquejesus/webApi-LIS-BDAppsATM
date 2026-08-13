using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoMovimiento
{
    public int IdMovimiento { get; set; }

    public string NumMovimiento { get; set; } = null!;

    public DateTime FechaMovimiento { get; set; }

    public string StatusMov { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int IdArea { get; set; }

    public int IdCliente { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public int? IdTipoMonedaMov { get; set; }

    public DateTime? FechaMov { get; set; }

    public string? Fluctuacion { get; set; }

    public string? NoPolizaFiscal { get; set; }

    public int? IdPolizaFiscal { get; set; }

    public DateTime? FechaPolizaFiscal { get; set; }

    public string? NoPolizaCancel { get; set; }

    public DateTime? FechaContabilizadoCancel { get; set; }

    public DateTime? FechaModifico { get; set; }

    public string? IdModifico { get; set; }

    public string? NoPolizaIva { get; set; }

    public DateTime? FechaContabilizadoIva { get; set; }

    public bool? Factoraje { get; set; }

    public string? SustituyeA { get; set; }

    public int TipoMovimiento { get; set; }

    public string? Observaciones { get; set; }

    public int IdReceptorComp { get; set; }

    public int IdSerieComplemento { get; set; }

    public string? NumOperacion { get; set; }

    public int? Tcespecial { get; set; }

    public virtual ICollection<GeneralCfdiRelacionado> GeneralCfdiRelacionados { get; set; } = new List<GeneralCfdiRelacionado>();

    public virtual ICollection<TraficoPagosAddendum> TraficoPagosAddenda { get; set; } = new List<TraficoPagosAddendum>();

    public virtual ICollection<TraficoRenglonMovimiento> TraficoRenglonMovimientos { get; set; } = new List<TraficoRenglonMovimiento>();
}
