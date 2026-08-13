using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoNotaCreditog
{
    public int IdNcreditog { get; set; }

    public int IdArea { get; set; }

    public string NumNcredito { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public int IdCliente { get; set; }

    public string StatusNcred { get; set; } = null!;

    public string? Observaciones { get; set; }

    public decimal MontoCredito { get; set; }

    public decimal IvaCredito { get; set; }

    public decimal MontoRetencion { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int? IdSerie { get; set; }

    public int? IdCompania { get; set; }

    public int? IdTipoMoneda { get; set; }

    public DateTime? FechaCancel { get; set; }

    public bool AsignaImporte { get; set; }

    public string? ImporteNota { get; set; }

    public int? TipoNota { get; set; }

    public bool NotaDirecta { get; set; }

    public string? NumGuia { get; set; }

    public int? IdUsoCfdi { get; set; }

    public int? FormaPago { get; set; }

    public int? MetodoPago { get; set; }

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual Companium? IdCompaniaNavigation { get; set; }

    public virtual TraficoSeries? IdSerieNavigation { get; set; }

    public virtual ICollection<TraficoNotaObservacionesGeneral> TraficoNotaObservacionesGenerals { get; set; } = new List<TraficoNotaObservacionesGeneral>();

    public virtual ICollection<TraficoRenglonNcreditog> TraficoRenglonNcreditogs { get; set; } = new List<TraficoRenglonNcreditog>();
}
