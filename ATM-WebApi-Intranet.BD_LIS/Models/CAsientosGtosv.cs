using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CAsientosGtosv
{
    public int IdReposicion { get; set; }

    public int? TipoReposicion { get; set; }

    public int NumReposicion { get; set; }

    public int IdCuenta { get; set; }

    public string? Debe { get; set; }

    public string? Haber { get; set; }

    public string? DescCuenta { get; set; }

    public int IdAciento { get; set; }

    public decimal? CantidadAciento { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public string? Idcr7 { get; set; }

    public string? Idcr8 { get; set; }

    public string? Grupos { get; set; }

    public int? IdCaja { get; set; }

    public string? TipoMovimiento { get; set; }

    public string? DescripcionDetalle { get; set; }

    public int IdCentrocosto { get; set; }

    public int? Factura { get; set; }

    public int? FacturaConsecutivo { get; set; }

    public decimal? FactorDeducible { get; set; }

    public int? IdTipoperacion { get; set; }

    public int? IdIva { get; set; }

    public int? IdRetencion { get; set; }

    public int? TipoMonto { get; set; }

    public int? IdConcepto { get; set; }

    public int? IdBasectrocosto { get; set; }

    public int? IdCentrocostoPersonal { get; set; }

    public int? IdCentrocostoTipoOperacion { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public int? IdCentrocostoLibre { get; set; }

    public int? IdClasificacion { get; set; }

    public virtual CCaja? IdCajaNavigation { get; set; }

    public virtual ContCentrocosto1 IdCentrocostoNavigation { get; set; } = null!;

    public virtual BancoConcepto? IdConceptoNavigation { get; set; }

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;
}
