using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpRecepfactMulticoncepto
{
    public int IdRecepfactdet { get; set; }

    public int Renglon { get; set; }

    public int? IdConcepto { get; set; }

    public string? Observaciones { get; set; }

    public string? ValorConcepto { get; set; }

    public decimal? MontoConcepto { get; set; }

    public int? TipoMonto { get; set; }

    public string? StatusRecepmultiple { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public string? Centrocosto { get; set; }

    public int? IdTipoperacion { get; set; }

    public decimal? FactorDeducible { get; set; }

    public string? NumGuia { get; set; }

    public int? IdBasectrocosto { get; set; }

    public bool? Excluido { get; set; }

    public int? IdAreaGuia { get; set; }

    public int? NoGuia { get; set; }

    public decimal? MontoFacturado { get; set; }

    public int? IdCentrocostoPersonal { get; set; }

    public int? IdCentrocostoTipoOperacion { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public int? IdCentrocostoLibre { get; set; }

    public int? IdCentrocostoUnidad { get; set; }

    public int? IdClasificacion { get; set; }

    public virtual CxpConcepto? IdConceptoNavigation { get; set; }

    public virtual GeneralIva IdIvaNavigation { get; set; } = null!;

    public virtual CxpRecepfactDet IdRecepfactdetNavigation { get; set; } = null!;

    public virtual GeneralRetencione IdRetencionNavigation { get; set; } = null!;
}
