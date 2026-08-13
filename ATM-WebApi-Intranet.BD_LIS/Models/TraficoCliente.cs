using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCliente
{
    public int IdCliente { get; set; }

    public int? DiasCredito { get; set; }

    public int IdPlaza { get; set; }

    public int ConsecCobranza { get; set; }

    public int Matriz { get; set; }

    public int AreaCobranza { get; set; }

    public decimal? TiempoCarga { get; set; }

    public decimal? TiempoDescarga { get; set; }

    public decimal? FactorIva { get; set; }

    public decimal? ValorPagoOperador { get; set; }

    public decimal? Latpos { get; set; }

    public decimal? Lonpos { get; set; }

    public decimal MontoManiobras { get; set; }

    public string Nombre { get; set; } = null!;

    public string Rfc { get; set; } = null!;

    public string Domicilio { get; set; } = null!;

    public string? Tel { get; set; }

    public string? Fax { get; set; }

    public string? Contacto1 { get; set; }

    public string? Contacto2 { get; set; }

    public string? CuentaCliente { get; set; }

    public string? SubctaCliente { get; set; }

    public string? PrNombre { get; set; }

    public string? ObservacionesCliente { get; set; }

    public string? TipoCliente { get; set; }

    public string? TipoCredito { get; set; }

    public int? Prioridad { get; set; }

    public string? Lunes { get; set; }

    public string? Martes { get; set; }

    public string? Omnionline { get; set; }

    public string? Miercoles { get; set; }

    public string? Jueves { get; set; }

    public string? Viernes { get; set; }

    public string? Sabado { get; set; }

    public string? ControlarPago { get; set; }

    public string? TipoPago { get; set; }

    public string? Instrucciones { get; set; }

    public string? SistOrigen { get; set; }

    public string NumCliente { get; set; } = null!;

    public decimal FactorKmscobro { get; set; }

    public int IdClienteplanta { get; set; }

    public int Personafisica { get; set; }

    public int? IdGpocliente { get; set; }

    public string? Email1 { get; set; }

    public string? Email2 { get; set; }

    public string? Email3 { get; set; }

    public decimal MontoCredito { get; set; }

    public decimal MontoAdvertencia { get; set; }

    public string CreditoActivo { get; set; } = null!;

    public int? TipoRetencion { get; set; }

    public int? ClienteQuePaga { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public int IdSeguro { get; set; }

    public string? AuxiliarCliente { get; set; }

    public int? ClienteSincobro { get; set; }

    public int? IdDesctosuterm { get; set; }

    public decimal PorcDesctosuterm { get; set; }

    public int? IdDesctofide { get; set; }

    public decimal? PorcDesctofide { get; set; }

    public int? Extranjero { get; set; }

    public string? NumClientext { get; set; }

    public string? Nombrext { get; set; }

    public int IdAddenda { get; set; }

    public int Asegurado { get; set; }

    public string Cp { get; set; } = null!;

    public int TipoXml { get; set; }

    public int? IdCobrador { get; set; }

    public string? IdIngreso { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaModifico { get; set; }

    public int IdClientePerm { get; set; }

    public string Estatus { get; set; } = null!;

    public int RepetirRemision { get; set; }

    public int IdCompania { get; set; }

    public string Nra { get; set; } = null!;

    public string Ubicacion1 { get; set; } = null!;

    public string Ubicacion2 { get; set; } = null!;

    public string Ubicacion3 { get; set; } = null!;

    public string? Comentarios { get; set; }

    public string CodigoDinet { get; set; } = null!;

    public int IdEjecutivo { get; set; }

    public string Instrucciones1 { get; set; } = null!;

    public string Instrucciones2 { get; set; } = null!;

    public int AddendaAmece { get; set; }

    public string CteAseguradora { get; set; } = null!;

    public string MostrarIeps { get; set; } = null!;

    public string Redondeo { get; set; } = null!;

    public int IdClientePemex { get; set; }

    public string? Contacto3 { get; set; }

    public string? Contacto4 { get; set; }

    public string? Contacto5 { get; set; }

    public string? Contacto6 { get; set; }

    public string? Referencia { get; set; }

    public string ClienteScmt { get; set; } = null!;

    public bool Procesado { get; set; }

    public int? IdUsoCfdi { get; set; }

    public int? ResponsableCliente { get; set; }

    public int? Cartacobroauto { get; set; }

    public int? EnvioEvidenciasAuto { get; set; }

    public int? ReferenciaCliente { get; set; }

    public int HorasCarga { get; set; }

    public int HorasDescarga { get; set; }

    public bool? FacturaCpSinliq { get; set; }

    public bool ContribuyenteRif { get; set; }

    public bool SectorPrimario { get; set; }

    public bool IntegranteSistemaFinanciero { get; set; }

    public string? MostrarBanco { get; set; }

    public decimal MontoAdvertenciaUsd { get; set; }

    public decimal MontoCreditoUsd { get; set; }

    public int BitacoraLibre { get; set; }

    public string? PolizaSeguro { get; set; }

    public string? SerieCliente { get; set; }

    public int? SapDiasCredito { get; set; }

    public bool? SapClienteCreado { get; set; }

    public bool? EsIntercompania { get; set; }

    public bool DesbloqueoCp { get; set; }

    public string? FormaPago { get; set; }

    public int? IdMultiEmpresaCobranza { get; set; }

    public int? SatIdMunicipio { get; set; }

    public int? SatIdLocalidad { get; set; }

    public int IdAddendaCompp { get; set; }

    public int IdRegimenFiscal { get; set; }

    public int? PorcentajeURefacciones { get; set; }

    public int? PorcentajeUMO { get; set; }

    public int? PorcentajeUOste { get; set; }

    public string? CodigoGsdb { get; set; }

    public int? IdPuntointeres { get; set; }

    public int? ClientePemex { get; set; }

    public string? DescFactura { get; set; }

    public string? FolioCobranza { get; set; }

    public bool? ModificarTextoFlete { get; set; }

    public virtual ICollection<BancoMovimiento> BancoMovimientos { get; set; } = new List<BancoMovimiento>();

    public virtual ICollection<ClienteTolerancium> ClienteTolerancia { get; set; } = new List<ClienteTolerancium>();

    public virtual ICollection<DespAgentead> DespAgenteads { get; set; } = new List<DespAgentead>();

    public virtual ICollection<DespPedido> DespPedidoIdClienteNavigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedido> DespPedidoIdDestinatarioNavigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedido> DespPedidoIdRemitenteNavigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedidoRenglon> DespPedidoRenglons { get; set; } = new List<DespPedidoRenglon>();

    public virtual ICollection<DespRelrutaremdest> DespRelrutaremdestIdDestinatarioNavigations { get; set; } = new List<DespRelrutaremdest>();

    public virtual ICollection<DespRelrutaremdest> DespRelrutaremdestIdRemitenteNavigations { get; set; } = new List<DespRelrutaremdest>();

    public virtual ICollection<DespRemolque> DespRemolques { get; set; } = new List<DespRemolque>();

    public virtual ICollection<DespRemolquesHistoriastatus> DespRemolquesHistoriastatuses { get; set; } = new List<DespRemolquesHistoriastatus>();

    public virtual ICollection<DespRutaOptima> DespRutaOptimas { get; set; } = new List<DespRutaOptima>();

    public virtual ICollection<DespSeguimientoAsignacion> DespSeguimientoAsignacions { get; set; } = new List<DespSeguimientoAsignacion>();

    public virtual ICollection<DespTipoevidenciaRelacion> DespTipoevidenciaRelacions { get; set; } = new List<DespTipoevidenciaRelacion>();

    public virtual ICollection<GeneralEmailGrupoenvio> GeneralEmailGrupoenvios { get; set; } = new List<GeneralEmailGrupoenvio>();

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual TraficoGpocliente? IdGpoclienteNavigation { get; set; }

    public virtual ConsSeguro IdSeguroNavigation { get; set; } = null!;

    public virtual ICollection<MttoOrden> MttoOrdens { get; set; } = new List<MttoOrden>();

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();

    public virtual ICollection<SacVideosCliente> SacVideosClientes { get; set; } = new List<SacVideosCliente>();

    public virtual ICollection<TlocalDemorasCpto> TlocalDemorasCptos { get; set; } = new List<TlocalDemorasCpto>();

    public virtual ICollection<TlocalDistancia> TlocalDistancia { get; set; } = new List<TlocalDistancia>();

    public virtual ICollection<TlocalLocalidad> TlocalLocalidads { get; set; } = new List<TlocalLocalidad>();

    public virtual ICollection<TlocalSolicitudDivision> TlocalSolicitudDivisions { get; set; } = new List<TlocalSolicitudDivision>();

    public virtual TlocalTarifaCliente? TlocalTarifaCliente { get; set; }

    public virtual ICollection<TlocalTarifa> TlocalTarifas { get; set; } = new List<TlocalTarifa>();

    public virtual ICollection<TraficoCartaCobro> TraficoCartaCobros { get; set; } = new List<TraficoCartaCobro>();

    public virtual ICollection<TraficoClienteDatosComppago> TraficoClienteDatosComppagos { get; set; } = new List<TraficoClienteDatosComppago>();

    public virtual ICollection<TraficoClienteExtCred> TraficoClienteExtCreds { get; set; } = new List<TraficoClienteExtCred>();

    public virtual ICollection<TraficoClienteNotificado> TraficoClienteNotificados { get; set; } = new List<TraficoClienteNotificado>();

    public virtual ICollection<TraficoConvenio> TraficoConvenioIdClienteNavigations { get; set; } = new List<TraficoConvenio>();

    public virtual ICollection<TraficoConvenio> TraficoConvenioIdDestinatarioNavigations { get; set; } = new List<TraficoConvenio>();

    public virtual ICollection<TraficoConvenio> TraficoConvenioIdRemitenteNavigations { get; set; } = new List<TraficoConvenio>();

    public virtual ICollection<TraficoDeposito> TraficoDepositos { get; set; } = new List<TraficoDeposito>();

    public virtual ICollection<TraficoEmail> TraficoEmails { get; set; } = new List<TraficoEmail>();

    public virtual ICollection<TraficoGuium> TraficoGuiumIdClienteNavigations { get; set; } = new List<TraficoGuium>();

    public virtual ICollection<TraficoGuium> TraficoGuiumIdDestinatarioNavigations { get; set; } = new List<TraficoGuium>();

    public virtual ICollection<TraficoGuium> TraficoGuiumIdRemitenteNavigations { get; set; } = new List<TraficoGuium>();

    public virtual ICollection<TraficoNotaCargo> TraficoNotaCargos { get; set; } = new List<TraficoNotaCargo>();

    public virtual ICollection<TraficoNotaCreditog> TraficoNotaCreditogs { get; set; } = new List<TraficoNotaCreditog>();

    public virtual ICollection<TraficoNotaCredito> TraficoNotaCreditos { get; set; } = new List<TraficoNotaCredito>();

    public virtual ICollection<TraficoRetroactivo> TraficoRetroactivoIdClienteNavigations { get; set; } = new List<TraficoRetroactivo>();

    public virtual ICollection<TraficoRetroactivo> TraficoRetroactivoIdDestinatarioNavigations { get; set; } = new List<TraficoRetroactivo>();

    public virtual ICollection<TraficoRetroactivo> TraficoRetroactivoIdRemitenteNavigations { get; set; } = new List<TraficoRetroactivo>();

    public virtual ICollection<PersonalPersonal> IdResponsables { get; set; } = new List<PersonalPersonal>();
}
