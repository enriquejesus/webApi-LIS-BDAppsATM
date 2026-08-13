using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoFacturaOrden
{
    public string Prefijo { get; set; } = null!;

    public int Consecutivo { get; set; }

    public int IdOrden { get; set; }

    public int IdRazon { get; set; }

    public int IdArea { get; set; }

    public DateTime Fecha { get; set; }

    public decimal Iva { get; set; }

    public decimal Total { get; set; }

    public int? Status { get; set; }

    public int? PorcPartes { get; set; }

    public int? PorcMo { get; set; }

    public int? PorcTe { get; set; }

    public decimal? CostoPartes { get; set; }

    public decimal? CostoMo { get; set; }

    public decimal? CostoTe { get; set; }

    public string? Observaciones { get; set; }

    public int? IdSerie { get; set; }

    public virtual ICollection<MttoFacturaOrdenDet> MttoFacturaOrdenDets { get; set; } = new List<MttoFacturaOrdenDet>();
}
