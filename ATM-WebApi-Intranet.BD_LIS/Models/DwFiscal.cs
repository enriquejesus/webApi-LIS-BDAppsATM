using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DwFiscal
{
    public int IdMovFiscal { get; set; }

    public int IdEncFiscal { get; set; }

    public int? IdValeinv { get; set; }

    public int? IdAreainv { get; set; }

    public int? IdAlmacen { get; set; }

    public int? TipoDocAlm { get; set; }

    public int? IdAreaguia { get; set; }

    public int? IdNoguia { get; set; }

    public int? Renguiaconcepto { get; set; }

    public int? IdRelacionpago { get; set; }

    public int? IdNcredito { get; set; }

    public int? Renrelacionpago { get; set; }

    public int? IdNcargo { get; set; }

    public int? IdArealiq { get; set; }

    public int? NoLiquidacion { get; set; }

    public int? Renliq { get; set; }

    public int? IdComp { get; set; }

    public int? IdAreaant { get; set; }

    public int? NoAnticipo { get; set; }

    public int? IdAnticipoCxp { get; set; }

    public int? IdSolcheque { get; set; }

    public int? IdCheque { get; set; }

    public int? IdTransferencia { get; set; }

    public int? IdMovimiento { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int? IdConciliacion { get; set; }

    public int? TipoDocCxP { get; set; }

    public int? IdAreaoste { get; set; }

    public int? IdValeoste { get; set; }

    public int? IdPago { get; set; }

    public int? IdCombfact { get; set; }

    public string? NumTarjeta { get; set; }

    public DateTime? FechaIave { get; set; }

    public string? Archivo { get; set; }

    public int? Consecutivo { get; set; }

    public int? IdReposicion { get; set; }

    public int? IdRenReposicion { get; set; }

    public int? IdPoliza { get; set; }

    public int? Partidacontable { get; set; }

    public int IdCuenta { get; set; }

    public DateTime? Fechapoliza { get; set; }

    public int? Periodo { get; set; }

    public decimal? Cargo { get; set; }

    public decimal? Abono { get; set; }

    public int? IdProveedor { get; set; }

    public int? IdCliente { get; set; }

    public int? IdPersonal { get; set; }

    public int? IdBanco { get; set; }

    public int? Generarfiscal { get; set; }

    public int? Infcompleta { get; set; }

    public int TipoColumna { get; set; }

    public int? TipoRenglonN2 { get; set; }

    public int? TipoGrupo { get; set; }

    public decimal? Monto { get; set; }

    public int? Naturaleza { get; set; }

    public string? DatosApertura { get; set; }

    public string? DatosCierre { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public int IdConfigcuenta { get; set; }

    public int TipoRenglonN1 { get; set; }

    public string? NumDocapertura { get; set; }

    public DateTime? FechaDocapertura { get; set; }

    public string? NumDoccierre { get; set; }

    public DateTime? FechaDoccierre { get; set; }

    public int IdTipoasiento { get; set; }

    public string? ConceptoIndividual { get; set; }

    public int? IdPagare { get; set; }

    public string? NoPolizafin { get; set; }

    public DateTime? FechaPolizafin { get; set; }

    public int? IdConcepto { get; set; }

    public int? IdCaja { get; set; }

    public int? IdSalida { get; set; }

    public int? IdRecibo { get; set; }

    public int? IdTipoperacion { get; set; }

    public string? Modulo { get; set; }

    public string? Version { get; set; }

    public int? IdRecepfact { get; set; }

    public decimal? FactorDeducible { get; set; }

    public int? Factura { get; set; }

    public int? FacturaConsecutivo { get; set; }

    public int? IdCompania { get; set; }

    public int? IdCompaniaOp { get; set; }

    public int? IdCompaniaUnid { get; set; }

    public int? Descuadre { get; set; }

    public decimal? MontoMonedaOriginal { get; set; }

    public decimal? TipoCambioOriginal { get; set; }

    public decimal? TipoCambioFechaconc { get; set; }

    public int? IdPrestamo { get; set; }

    public int? IdSolicitudPago { get; set; }

    public virtual ICollection<ContPolizadet> ContPolizadets { get; set; } = new List<ContPolizadet>();

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;

    public virtual GeneralIva IdIvaNavigation { get; set; } = null!;

    public virtual GeneralRetencione IdRetencionNavigation { get; set; } = null!;

    public virtual ContTipoasiento IdTipoasientoNavigation { get; set; } = null!;

    public virtual DwFiscalTipocolumna TipoColumnaNavigation { get; set; } = null!;

    public virtual DwFiscalTiporenglon TipoRenglonN1Navigation { get; set; } = null!;
}
