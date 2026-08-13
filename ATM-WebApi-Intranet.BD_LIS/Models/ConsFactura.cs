using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsFactura
{
    public int IdFacturacons { get; set; }

    public int IdFactura { get; set; }

    public int IdAreaconsolidado { get; set; }

    public int IdSolicitud { get; set; }

    public int IdPlazaorigen { get; set; }

    public int IdPlazadestino { get; set; }

    public string RemitenteNombre { get; set; } = null!;

    public string RemitenteDomicilio { get; set; } = null!;

    public string RemitenteRfc { get; set; } = null!;

    public string DestinatarioNombre { get; set; } = null!;

    public string DestinatarioDomicilio { get; set; } = null!;

    public string DestinatarioRfc { get; set; } = null!;

    public string RecogerEn { get; set; } = null!;

    public string EntregarEn { get; set; } = null!;

    public decimal Tarifaporpeso { get; set; }

    public decimal Valordeclarado { get; set; }

    public int AplicaSeguro { get; set; }

    public decimal MontoSeguro { get; set; }

    public int AplicaRecoleccion { get; set; }

    public decimal MontoRecoleccion { get; set; }

    public int AplicaEntrega { get; set; }

    public decimal MontoEntrega { get; set; }

    public decimal MontoManiobrasCarga { get; set; }

    public decimal MontoOtros { get; set; }

    public string NumFactura { get; set; } = null!;

    public DateTime FechaFactura { get; set; }

    public decimal Total { get; set; }

    public decimal MontoManiobrasDescarga { get; set; }

    public decimal Subtotal { get; set; }

    public decimal MontoIva { get; set; }

    public decimal MontoRetencion { get; set; }

    public decimal FactorIva { get; set; }

    public decimal FactorRetencion { get; set; }

    public decimal Flete { get; set; }

    public int IdStatusFactura { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdSerie { get; set; }

    public int IdDestinatario { get; set; }

    public int IdRemitente { get; set; }

    public int IdCliente { get; set; }

    public int IdStatusSeg { get; set; }

    public int IdAreacobranza { get; set; }

    public int IdSeguro { get; set; }

    public int IdTipocredito { get; set; }

    public string Observaciones { get; set; } = null!;

    public int Tipofactura { get; set; }

    public int IdSucursalposicion { get; set; }

    public int PorTransferir { get; set; }

    public int TipoDoc { get; set; }

    public string ClienteNombre { get; set; } = null!;

    public string MotivoCancelacion { get; set; } = null!;

    public string Referencia { get; set; } = null!;

    public string SustituyeDocumento { get; set; } = null!;

    public int IdTipoMoneda { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public int IdRetencion { get; set; }

    public int IdMetodoPago { get; set; }

    public string NoCuenta { get; set; } = null!;

    public string Campo1 { get; set; } = null!;

    public string Campo2 { get; set; } = null!;

    public string Campo3 { get; set; } = null!;

    public string Campo4 { get; set; } = null!;

    public string Campo5 { get; set; } = null!;

    public string Campo6 { get; set; } = null!;

    public string Campo7 { get; set; } = null!;

    public string Campo8 { get; set; } = null!;

    public string Campo9 { get; set; } = null!;

    public int AplicaAdicional { get; set; }

    public decimal MontoAdicional { get; set; }

    public string? AgenteAduanal { get; set; }

    public int IdAgentead { get; set; }

    public int TipoViaje { get; set; }

    public int ClasifFact { get; set; }

    public int IdCpac { get; set; }

    public int CpacKms { get; set; }

    public int IdUsoCfdi { get; set; }

    public string NumPedimento { get; set; } = null!;

    public int IdFormaPago { get; set; }

    public string? Refacturar { get; set; }

    public int IdProductoServicio { get; set; }

    public int IdClaveUnidad { get; set; }

    public int IdTipoExportacion { get; set; }

    public int? IdPeriodicidad { get; set; }

    public int? IdMeses { get; set; }

    public int? AnioPeriodicidad { get; set; }

    public int IdObjetoImpuesto { get; set; }

    public bool? EsSustitucion { get; set; }

    public string? NumGuiaRelacionado { get; set; }

    public int? IdAreaRelacionado { get; set; }

    public string? CfdiRelacionado { get; set; }

    public int? IdMotivoCancela { get; set; }

    public virtual ICollection<ConsFacturaCfdiRelacionado> ConsFacturaCfdiRelacionados { get; set; } = new List<ConsFacturaCfdiRelacionado>();

    public virtual ICollection<ConsFacturaOtro> ConsFacturaOtros { get; set; } = new List<ConsFacturaOtro>();

    public virtual ICollection<ConsFacturadet> ConsFacturadets { get; set; } = new List<ConsFacturadet>();

    public virtual GeneralArea IdAreacobranzaNavigation { get; set; } = null!;

    public virtual GeneralArea IdAreaconsolidadoNavigation { get; set; } = null!;

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Cliente IdDestinatarioNavigation { get; set; } = null!;

    public virtual Factura IdFacturaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazadestinoNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaorigenNavigation { get; set; } = null!;

    public virtual Cliente IdRemitenteNavigation { get; set; } = null!;

    public virtual GeneralRetencione IdRetencionNavigation { get; set; } = null!;

    public virtual ConsSeguro IdSeguroNavigation { get; set; } = null!;

    public virtual TraficoSerieGuium IdSerieNavigation { get; set; } = null!;

    public virtual ConsSolicitud IdSolicitudNavigation { get; set; } = null!;

    public virtual FacturaStatus IdStatusFacturaNavigation { get; set; } = null!;

    public virtual FacturaStatusseguimiento IdStatusSegNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalposicionNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;

    public virtual ConsTipocredito IdTipocreditoNavigation { get; set; } = null!;

    public virtual FacturaTipo TipofacturaNavigation { get; set; } = null!;
}
