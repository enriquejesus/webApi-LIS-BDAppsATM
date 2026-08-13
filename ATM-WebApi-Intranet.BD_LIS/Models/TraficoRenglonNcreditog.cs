using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonNcreditog
{
    public int IdNcreditog { get; set; }

    public int Consecutivo { get; set; }

    public int IdOtro { get; set; }

    public decimal Monto { get; set; }

    public decimal FactorIva { get; set; }

    public string DescRenncred { get; set; } = null!;

    public decimal MontoIva { get; set; }

    public decimal MontoRetencion { get; set; }

    public decimal PorcRetencion { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public string? Observaciones { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public int? IdCentrocostoPersonal { get; set; }

    public int? IdCentrocostoUnidad { get; set; }

    public int? IdCentrocostoTipoOperacion { get; set; }

    public int? IdCentrocostoLibre { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public virtual TraficoNotaCreditog IdNcreditogNavigation { get; set; } = null!;
}
