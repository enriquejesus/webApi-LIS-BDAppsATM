using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LisTmpPolizaDetalleBase
{
    public short Spid { get; set; }

    public int IdDb { get; set; }

    public DateTime FechaRegistro { get; set; }

    public DateTime FechaGeneracion { get; set; }

    public int IdConfigcuenta { get; set; }

    public int? IdTipocont { get; set; }

    public int? IdModulo { get; set; }

    public string? Modulo { get; set; }

    public int? IdActividad { get; set; }

    public int? IdAccion { get; set; }

    public int? IdAgrupador { get; set; }

    public string? Agrupador { get; set; }

    public int? IdEmpresa { get; set; }

    public int? IdArea { get; set; }

    public int? IdAlmacen { get; set; }

    public int? GrupoBase { get; set; }

    public int? IdCaja { get; set; }

    public int? TipoReposicion { get; set; }

    public int? IdCuenta { get; set; }

    public string? Esnivelhoja { get; set; }

    public string? ConceptoIndividual { get; set; }

    public int? IdPoliza { get; set; }

    public int? NumPartida { get; set; }

    public string? IdUsuarioDoc { get; set; }

    public string? IdUsuario { get; set; }

    public decimal? MmCargo { get; set; }

    public decimal? MmAbono { get; set; }

    public int? IdConsecutivo { get; set; }

    public string? Referencia { get; set; }

    public string? OpcionMenu { get; set; }

    public string? NumCuentaFull { get; set; }

    public string? DescripcionCuenta { get; set; }

    public int? IdCentrocosto { get; set; }

    public string? Centrocosto { get; set; }

    public int? TipoCentroCosto { get; set; }

    public int? IdCentrocostoClase { get; set; }

    public int? Idmovfiscal { get; set; }

    public string? NumCheque { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int? IdAnticipo { get; set; }

    public int? IdTransferencia { get; set; }

    public int? IdMovimiento { get; set; }

    public int? NoLiquidacion { get; set; }

    public int? IdConcepto { get; set; }

    public int? IdNoguia { get; set; }

    public int? NoAnticipo { get; set; }

    public int? IdComp { get; set; }

    public int? IdReposicion { get; set; }

    public int? IdCompania { get; set; }

    public int? IdCompaniaOp { get; set; }

    public int? IdCompaniaUnid { get; set; }

    public int? IdXml { get; set; }

    public string? Segmento1 { get; set; }

    public string? Segmento2 { get; set; }

    public string? Segmento3 { get; set; }

    public string? Segmento4 { get; set; }

    public string? Segmento5 { get; set; }

    public string? Segmento6 { get; set; }

    public string? Segm1format { get; set; }

    public string? Segm2format { get; set; }

    public string? Segm3format { get; set; }

    public string? Segm4format { get; set; }

    public string? Segm5format { get; set; }

    public string? Segm6format { get; set; }

    public string? NumFactura { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int? Fluctuacion { get; set; }

    public decimal? FactorDeducible { get; set; }

    public int? IdTipoperacion { get; set; }

    public int? IdIva { get; set; }

    public int? IdRetencion { get; set; }

    public int? TipoMonto { get; set; }

    public int? Deducible { get; set; }

    public int? Factura { get; set; }

    public int? FacturaConsecutivo { get; set; }

    public int? IdFactura { get; set; }

    public string? Uuid { get; set; }

    public string? ComodinIdUnidad { get; set; }

    public int? ComodinIdAreaConexion { get; set; }

    public int? ComodinIdAreaDocumento { get; set; }

    public int? ComodinIdAreaRenglonLiq { get; set; }

    public int? ComodinIdOperador { get; set; }

    public int? ComodinIdProveedor { get; set; }

    public int? ComodinSincta { get; set; }

    public int? ComodinIdRazon { get; set; }

    public int? ComodinIdCliente { get; set; }

    public string? IdPkDocorigen { get; set; }

    public string? IdPk2Docorigen { get; set; }

    public string? IdPk3Docorigen { get; set; }

    public string? NombreDocumentobase { get; set; }

    public string? RefDocumentobase { get; set; }

    public int? IdAccionMensaje { get; set; }

    public string? CentrocostoVisual { get; set; }

    public string? IdMulticentroscosto { get; set; }
}
