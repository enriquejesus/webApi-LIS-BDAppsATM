using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoNotaCargo
{
    public int IdArea { get; set; }

    public int IdNcargo { get; set; }

    public string NumNcargo { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public int IdCliente { get; set; }

    public string StatusNcargo { get; set; } = null!;

    public string ObservacionesCargo { get; set; } = null!;

    public decimal MontoCargo { get; set; }

    public decimal IvaCargo { get; set; }

    public int NoGuia { get; set; }

    public string NumGuia { get; set; } = null!;

    public int IdAreaguia { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public decimal MontoRetencion { get; set; }

    public int StatusFiscal { get; set; }

    public int? IdSerie { get; set; }

    public DateTime? FechaCancel { get; set; }

    public string? NoPolizaCancel { get; set; }

    public DateTime? FechaContabilizadoCancel { get; set; }

    public int? Fiscal { get; set; }

    public int IdCompania { get; set; }

    public int IdTipoOperacion { get; set; }

    public int? IdUsoCfdi { get; set; }

    public int? FormaPago { get; set; }

    public int? MetodoPago { get; set; }

    public int IdNotacreditog { get; set; }

    public decimal MontoPago { get; set; }

    public bool EsNuevo { get; set; }

    public DateTime? FechaPago { get; set; }

    public string? NoCarta { get; set; }

    public bool NoCartaAnt { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public int NoTransferenciaCobranza { get; set; }

    public DateTime? FechaConfirmacion { get; set; }

    public virtual ICollection<GeneralCfdiRelacionado> GeneralCfdiRelacionados { get; set; } = new List<GeneralCfdiRelacionado>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;

    public virtual ICollection<TraficoNotaCargoObservacione> TraficoNotaCargoObservaciones { get; set; } = new List<TraficoNotaCargoObservacione>();

    public virtual ICollection<TraficoRenglonNcargo> TraficoRenglonNcargos { get; set; } = new List<TraficoRenglonNcargo>();
}
