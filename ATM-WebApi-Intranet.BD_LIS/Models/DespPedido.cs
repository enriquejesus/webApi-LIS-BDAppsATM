using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedido
{
    public int IdArea { get; set; }

    public int IdPedido { get; set; }

    public int? StatusPedido { get; set; }

    public int? IdCliente { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdRemitente { get; set; }

    public int? IdDestino { get; set; }

    public int? IdDestinatario { get; set; }

    public int? IdFraccion { get; set; }

    public int? KmsEntrega { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int? TipoUnidadMotriz { get; set; }

    public int? TipoUnidadRem1 { get; set; }

    public int? TipoUnidadRem2 { get; set; }

    public int? IdOperador { get; set; }

    public int? IdOperador2 { get; set; }

    public int? IdProducto { get; set; }

    public int? IdRuta { get; set; }

    public int? NoViaje { get; set; }

    public int? NoGuia { get; set; }

    public int? IdStatusUnidad { get; set; }

    public int? IdConvenio { get; set; }

    public DateTime? FPedido { get; set; }

    public DateTime? FProgRecoleccion { get; set; }

    public DateTime? FProgEntrega { get; set; }

    public DateTime? FechaConfirmacion { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FRealRecoleccion { get; set; }

    public DateTime? FRealEntrega { get; set; }

    public DateTime? FArriboProg { get; set; }

    public DateTime? FArriboReal { get; set; }

    public DateTime? FCargaInicio { get; set; }

    public DateTime? FCargaFinReal { get; set; }

    public DateTime? FCargaFinProg { get; set; }

    public DateTime? FSalidaProg { get; set; }

    public DateTime? FSalidaReal { get; set; }

    public DateTime? FRegresoProg { get; set; }

    public DateTime? FRegresoReal { get; set; }

    public DateTime? FCariniReal { get; set; }

    public DateTime? FCarfinReal { get; set; }

    public DateTime? FDesiniReal { get; set; }

    public DateTime? FDesfinReal { get; set; }

    public DateTime? FCariniProg { get; set; }

    public DateTime? FCarfinProg { get; set; }

    public DateTime? FDesiniProg { get; set; }

    public DateTime? FDesfinProg { get; set; }

    public DateTime? FStatusUnidad { get; set; }

    public decimal? ValorUnitario { get; set; }

    public decimal? ConvenidoTonelada { get; set; }

    public decimal? Flete { get; set; }

    public decimal? Seguro { get; set; }

    public decimal? Maniobras { get; set; }

    public decimal? Autopistas { get; set; }

    public decimal? Otros { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? IvaPedido { get; set; }

    public decimal? CobroViajeKms { get; set; }

    public decimal? Kilos { get; set; }

    public decimal? Pies { get; set; }

    public decimal? DifArribo { get; set; }

    public decimal? DifCarga { get; set; }

    public decimal? DifSalida { get; set; }

    public decimal? HrsViaje { get; set; }

    public decimal? DifRegreso { get; set; }

    public decimal? Rendimiento { get; set; }

    public string? NoRemision { get; set; }

    public string? RecogerEn { get; set; }

    public string? EntregarEn { get; set; }

    public string? ValorDeclarado { get; set; }

    public string? ObservacionesPedido { get; set; }

    public string? MotivoCancelacion { get; set; }

    public string? IdIngreso { get; set; }

    public string? ObservacionesFact { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdDolly { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? NoEmbarque { get; set; }

    public string? NoAnden { get; set; }

    public string? Observaciones { get; set; }

    public string? MaterialPeligroso { get; set; }

    public string? Instrucciones { get; set; }

    public string? ConfirmarPedido { get; set; }

    public string? TipoPago { get; set; }

    public string? TipoCobro { get; set; }

    public string? TipoServ { get; set; }

    public string? IdLinearem1 { get; set; }

    public string? IdLinearem2 { get; set; }

    public string IdContenedor1 { get; set; } = null!;

    public string IdContenedor1b { get; set; } = null!;

    public int? FLiberadocarga { get; set; }

    public int? FLiberadocdesc { get; set; }

    public string? SistOrigen { get; set; }

    public int IdResponsable { get; set; }

    public int IdJefeflota { get; set; }

    public string? NoKit { get; set; }

    public int? Opcionfact { get; set; }

    public int IdTipoOperacion { get; set; }

    public int Urgente { get; set; }

    public int? IdAreaGuia { get; set; }

    public int? NoFacturable { get; set; }

    public decimal? Thermotempmax { get; set; }

    public int IdTipoCancelacion { get; set; }

    public int IdContrato { get; set; }

    public int IdAreaconvenio { get; set; }

    public int IdClienteconvenio { get; set; }

    public string? NumVapor { get; set; }

    public string? Bl { get; set; }

    public int CrearGuia { get; set; }

    public string? FolioNumguia { get; set; }

    public int? FolioIdserieguia { get; set; }

    public int? IdConfigguia { get; set; }

    public int? IdAreaant { get; set; }

    public int? IdPedidoant { get; set; }

    public int? FEntrada { get; set; }

    public int? IdTransportistaexpo { get; set; }

    public int? IdTransportistaimpo { get; set; }

    public int IdPedidopk { get; set; }

    public string NumPedido { get; set; } = null!;

    public int IdPlaza { get; set; }

    public string Posicion { get; set; } = null!;

    public int IdTipoUbicacion { get; set; }

    public int IdEstacion { get; set; }

    public int IdStatusseg { get; set; }

    public int PorCargar { get; set; }

    public int Cargado { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }

    public string? Campo3 { get; set; }

    public string? Campo4 { get; set; }

    public string? Campo5 { get; set; }

    public string? Campo6 { get; set; }

    public string? Campo7 { get; set; }

    public string? Campo8 { get; set; }

    public string? Campo9 { get; set; }

    public string Confirmacion { get; set; } = null!;

    public DateTime? FStatusPedido { get; set; }

    public DateTime? FCambioStatus { get; set; }

    public DateTime? FLiberadoReparacion { get; set; }

    public int Reparacion { get; set; }

    public int IdAreaCambio { get; set; }

    public string Fila { get; set; } = null!;

    public string Cajon { get; set; } = null!;

    public int TipoConsolidacion { get; set; }

    public int IdDestino2 { get; set; }

    public int FolioDano { get; set; }

    public string DanoDetalle { get; set; } = null!;

    public DateTime? FechaRecibido { get; set; }

    public int IdDestinatario2 { get; set; }

    public string ReparacionDesc { get; set; } = null!;

    public int PedidoCreado { get; set; }

    public int CapacidadRem1 { get; set; }

    public int UtilizacionRem1 { get; set; }

    public int IdSolicitud { get; set; }

    public int EstatusSac { get; set; }

    public decimal Tarifa { get; set; }

    public string IdAutorizo { get; set; } = null!;

    public DateTime? FDespProg { get; set; }

    public int IdPedidoMaestro { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public string? NumAduanero { get; set; }

    public DateTime? FechaAduanero { get; set; }

    public string? TipoRendThermo { get; set; }

    public DateTime? FArriboLugarCargaProg { get; set; }

    public DateTime? FArriboLugarCargaReal { get; set; }

    public string? IdContenedor1c { get; set; }

    public string? IdContenedor1d { get; set; }

    public int IdTipoUnidad { get; set; }

    public int? IdClasificacionmov { get; set; }

    public int? IdTipoMovimiento { get; set; }

    public int? IdClienteFinal { get; set; }

    public string Riesgo { get; set; } = null!;

    public string? Orden { get; set; }

    public string? Manifiesto { get; set; }

    public string? Delivery { get; set; }

    public bool? RequiereManiobra { get; set; }

    public int FacturarA { get; set; }

    public string NumRefEdi { get; set; } = null!;

    public string NoRemision2 { get; set; } = null!;

    public int IdRemitenteDos { get; set; }

    public int IdDestinatarioDos { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public string PedidoPortalEmbarcador { get; set; } = null!;

    public int IdTipoExportacion { get; set; }

    public bool? LogInversa { get; set; }

    public decimal? PesoBrutoVehicular { get; set; }

    public int? IdRegimenAduanero { get; set; }

    public virtual ICollection<DespAsignaciondet> DespAsignaciondets { get; set; } = new List<DespAsignaciondet>();

    public virtual ICollection<DespEncuestum> DespEncuesta { get; set; } = new List<DespEncuestum>();

    public virtual ICollection<DespEvidenciaImagen> DespEvidenciaImagens { get; set; } = new List<DespEvidenciaImagen>();

    public virtual DespPedidoDetalle? DespPedidoDetalle { get; set; }

    public virtual ICollection<DespPedidoProducto> DespPedidoProductos { get; set; } = new List<DespPedidoProducto>();

    public virtual ICollection<DespRegistroEntsal> DespRegistroEntsals { get; set; } = new List<DespRegistroEntsal>();

    public virtual ICollection<DespRemolquecontrol> DespRemolquecontrolIdPedidopkExpoNavigations { get; set; } = new List<DespRemolquecontrol>();

    public virtual ICollection<DespRemolquecontrol> DespRemolquecontrolIdPedidopkImpoNavigations { get; set; } = new List<DespRemolquecontrol>();

    public virtual ICollection<DespRemolque> DespRemolques { get; set; } = new List<DespRemolque>();

    public virtual ICollection<DespRemolquesHistoriastatuspedido> DespRemolquesHistoriastatuspedidos { get; set; } = new List<DespRemolquesHistoriastatuspedido>();

    public virtual TlocalClasificacionmov? IdClasificacionmovNavigation { get; set; }

    public virtual TraficoCliente? IdClienteNavigation { get; set; }

    public virtual DespPedidoConfigguium? IdConfigguiaNavigation { get; set; }

    public virtual DespContenedore IdContenedor1Navigation { get; set; } = null!;

    public virtual DespContenedore IdContenedor1bNavigation { get; set; } = null!;

    public virtual DespContrato IdContratoNavigation { get; set; } = null!;

    public virtual TraficoCliente? IdDestinatarioNavigation { get; set; }

    public virtual TraficoPlaza? IdDestinoNavigation { get; set; }

    public virtual PersonalPersonal IdJefeflotaNavigation { get; set; } = null!;

    public virtual PersonalPersonal? IdOperador2Navigation { get; set; }

    public virtual PersonalPersonal? IdOperadorNavigation { get; set; }

    public virtual TraficoPlaza? IdOrigenNavigation { get; set; }

    public virtual DespPedidoMaestro IdPedidoMaestroNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;

    public virtual TraficoCliente? IdRemitenteNavigation { get; set; }

    public virtual PersonalPersonal IdResponsableNavigation { get; set; } = null!;

    public virtual TraficoRutum? IdRutaNavigation { get; set; }

    public virtual DespPedidostatusseguimiento IdStatussegNavigation { get; set; } = null!;

    public virtual DespPedidoTipocancelacion IdTipoCancelacionNavigation { get; set; } = null!;

    public virtual SatTipoExportacion IdTipoExportacionNavigation { get; set; } = null!;

    public virtual TlocalTipomov? IdTipoMovimientoNavigation { get; set; }

    public virtual DespTipooperacion IdTipoOperacionNavigation { get; set; } = null!;

    public virtual DespPedidotipoubicacion IdTipoUbicacionNavigation { get; set; } = null!;

    public virtual MttoTiposUnidade IdTipoUnidadNavigation { get; set; } = null!;

    public virtual MttoUnidade? IdUnidadNavigation { get; set; }

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();

    public virtual ICollection<RoutechPedido> RoutechPedidos { get; set; } = new List<RoutechPedido>();

    public virtual DespPedidostatus? StatusPedidoNavigation { get; set; }

    public virtual DespTiposervicio? TipoServNavigation { get; set; }

    public virtual TraficoConvenio? TraficoConvenio { get; set; }

    public virtual TraficoGuium? TraficoGuium { get; set; }

    public virtual ICollection<TraficoViajePedido> TraficoViajePedidos { get; set; } = new List<TraficoViajePedido>();
}
