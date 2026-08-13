using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaAdicionale
{
    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public int IdCobrador { get; set; }

    public string IdUnidad { get; set; } = null!;

    public int IdPersonal { get; set; }

    public int NoViaje { get; set; }

    public decimal? Detraccion { get; set; }

    public string? OrdenServicio { get; set; }

    public string? ConfVehicular { get; set; }

    public string? CargaUtil { get; set; }

    public decimal? ValorReferencial { get; set; }

    public string? Confirmado { get; set; }

    public string? Aetc { get; set; }

    public string? IdCpo { get; set; }

    public string? OrigenCodigo { get; set; }

    public string? DestinoCodigo { get; set; }

    public int? IdCliente2 { get; set; }

    public string? Clave { get; set; }

    public string? Planta { get; set; }

    public DateTime? FechaViajeIni { get; set; }

    public DateTime? FechaViajeFin { get; set; }

    public int? IdUsoCfdi { get; set; }

    public int? IdFormaPago { get; set; }

    public string? NumPedimento { get; set; }

    public int? IdProductoServicio { get; set; }

    public int? IdClaveUnidad { get; set; }

    public decimal? MontoTipoCambioAjuste { get; set; }

    public int IdOtro { get; set; }

    public string IdOtroDesc { get; set; } = null!;

    public string? TipoComplemento { get; set; }

    public string Campo3Ext { get; set; } = null!;

    public int? IdSolicitudCancela { get; set; }

    public int FacturarA { get; set; }

    public decimal MontoAnticipoTotal { get; set; }

    public decimal MontoAnticipoAplicado { get; set; }

    public string NoRemision2 { get; set; } = null!;

    public int? IdBasectrocosto { get; set; }

    public string ObservacionesGuia2 { get; set; } = null!;

    public string? SerieCliente { get; set; }

    public string? NoRefCobranza { get; set; }

    public string? ProcesadoSapCp { get; set; }

    public string? ProcesadoSapCpCancel { get; set; }

    public int IdRemitenteDos { get; set; }

    public int IdDestinatarioDos { get; set; }

    public int IdAsignacion { get; set; }

    public string NumAsignacion { get; set; } = null!;

    public int? FacturaConciliable { get; set; }

    public int? IdClientePaga { get; set; }

    public string CartaPorteMadre { get; set; } = null!;

    public int? IdLiquidacionTercero { get; set; }

    public int? IdConfiguracionAutotransporte { get; set; }

    public int? IdTipoPermisoSat { get; set; }

    public string? FolioPermisoSat { get; set; }

    public int? AutomaticaMtto { get; set; }

    public int? IdPaisAdicionales { get; set; }

    public string? AseguradoraCarga { get; set; }

    public string? NoPolizaCarta { get; set; }

    public string? PrimaSeguroCarga { get; set; }

    public bool Clonacion { get; set; }

    public string? NumGuiaClonada { get; set; }

    public int? AreaGuiaClonada { get; set; }

    public bool CancelaPrefactura { get; set; }

    public bool CancelaPedido { get; set; }

    public string? NoIdentificacionFlete { get; set; }

    public string? CfdiRelacionado { get; set; }

    public bool Importacionfactxml { get; set; }

    public int? IdObjetoImpuesto { get; set; }

    public int IdTipoExportacion { get; set; }

    public int? IdPeriodicidad { get; set; }

    public int? IdMeses { get; set; }

    public int? AnioPeriodicidad { get; set; }

    public decimal MontoPagoFactura { get; set; }

    public decimal MontoPagoCargo { get; set; }

    public bool PagosAnteriores { get; set; }

    public int? AddendaGenerica { get; set; }

    public string OrdenCompra { get; set; } = null!;

    public string? DescFleteFactura { get; set; }

    public int? UnidadMedidaFleteEspecial { get; set; }

    public string? FilteringId { get; set; }

    public string? Scac { get; set; }

    public string? ShipperAccount { get; set; }

    public string? Vrid { get; set; }

    public bool? RelacionFacturaCcp { get; set; }

    public int? IdRegimenAduanero { get; set; }

    public bool? LogInversa { get; set; }

    public decimal? PesoBrutoVehicular { get; set; }

    public string? IdCcp { get; set; }

    public string? VersionccpTlocal { get; set; }

    public bool? CalcularPesoVehicular { get; set; }

    public int? PorcentajeURefacciones { get; set; }

    public int? PorcentajeUMO { get; set; }

    public int? PorcentajeUOste { get; set; }

    public string CondicionesPagoAmazon { get; set; } = null!;

    public int IdShipperAccount { get; set; }

    public bool? PreCancelar { get; set; }

    public int? Doda { get; set; }

    public int IdProceso { get; set; }

    public decimal? FleteOriginal { get; set; }

    public decimal? DescuentoFlete { get; set; }

    public decimal CobroLavado { get; set; }

    public string? NumPedidoFacturaSap { get; set; }

    public virtual SatClaveUnidad? IdClaveUnidadNavigation { get; set; }

    public virtual SatMetodoPago? IdFormaPagoNavigation { get; set; }

    public virtual SatMese? IdMesesNavigation { get; set; }

    public virtual SatObjetoImpuesto? IdObjetoImpuestoNavigation { get; set; }

    public virtual GeneralPai? IdPaisAdicionalesNavigation { get; set; }

    public virtual SatPeriodicidad? IdPeriodicidadNavigation { get; set; }

    public virtual SatProductoServicio? IdProductoServicioNavigation { get; set; }

    public virtual SatTipoExportacion IdTipoExportacionNavigation { get; set; } = null!;

    public virtual SatUsoCfdi? IdUsoCfdiNavigation { get; set; }
}
