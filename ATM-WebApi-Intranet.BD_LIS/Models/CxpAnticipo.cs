using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpAnticipo
{
    public int IdAnticipo { get; set; }

    public string NumAnticipo { get; set; } = null!;

    public DateTime? FechaAnticipo { get; set; }

    public int? IdRecepfact { get; set; }

    public string? Descripcion { get; set; }

    public int? Renglon { get; set; }

    public decimal? MontoAnticipo { get; set; }

    public decimal? MontoSaldo { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? StatusAnticipo { get; set; }

    public int? IdProveedor { get; set; }

    public int? IdConcepto { get; set; }

    public int? IdSolcheque { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int IdArea { get; set; }

    public int? IdMonedaBase { get; set; }

    public int? IdTipoMoneda { get; set; }

    public decimal? MontoTipoCambio { get; set; }

    public decimal? IvaAnticipo { get; set; }

    public string? IdCancelo { get; set; }

    public string? MotivoCancelacion { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public decimal? MontoAplicado { get; set; }

    public DateTime? FechaPagoAnticipo { get; set; }

    public decimal MontoPagoAnticipo { get; set; }

    public DateTime? FechaSaldoAnticipo { get; set; }

    public decimal? PorcIva { get; set; }

    public string? NoPolizaCancel { get; set; }

    public DateTime? FechaContabilizadoCancel { get; set; }

    public int? Consideraconsulta { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int? IdIva { get; set; }

    public int IdTipoperacion { get; set; }

    public decimal FactorDeducible { get; set; }

    public string? NoPolizaAnt { get; set; }

    public DateTime? FechaContabilizadoAnt { get; set; }

    public int IdMultiEmpresa { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public int? IdCentrocostoLibre { get; set; }

    public int? IdSucursal { get; set; }

    public virtual ICollection<CxpAnticipoDet> CxpAnticipoDets { get; set; } = new List<CxpAnticipoDet>();

    public virtual CxpConcepto? IdConceptoNavigation { get; set; }

    public virtual GeneralIva? IdIvaNavigation { get; set; }

    public virtual CxpProveedor? IdProveedorNavigation { get; set; }
}
