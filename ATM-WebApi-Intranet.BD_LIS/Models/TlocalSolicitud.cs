using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalSolicitud
{
    public int IdSolicitud { get; set; }

    public string NumSolicitud { get; set; } = null!;

    public int IdAgentead { get; set; }

    public int IdTipoMovimiento { get; set; }

    public int IdArea { get; set; }

    public int IdCliente { get; set; }

    public string IdRemolque { get; set; } = null!;

    public DateTime FechaSolicitud { get; set; }

    public string? IdLinearem { get; set; }

    public string IdIngreso { get; set; } = null!;

    public int IdAreasolicito { get; set; }

    public DateTime FechaIngreso { get; set; }

    public int IdSolicito { get; set; }

    public string Observaciones { get; set; } = null!;

    public int Status { get; set; }

    public DateTime FechaCompromiso { get; set; }

    public int Prioridad { get; set; }

    public string? Referencia { get; set; }

    public int IdPuente { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaUltmodif { get; set; }

    public int IdOrigen { get; set; }

    public int IdDestino { get; set; }

    public int Opcionfact { get; set; }

    public int StatusCobro { get; set; }

    public int IdTransferencia { get; set; }

    public decimal MontoTarifa { get; set; }

    public decimal MontoConceptos { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int? IdAreaFactura { get; set; }

    public int? NoGuia { get; set; }

    public int? IdPedido { get; set; }

    public int? IdAreaPedido { get; set; }

    public int Distancia { get; set; }

    public int OpcionCp { get; set; }

    public string? NumCartaporte { get; set; }

    public decimal MontoTarifaMov { get; set; }

    public int? IdMonedaMov { get; set; }

    public int NoViajeReferencia { get; set; }

    public string? TipoServ { get; set; }

    public decimal? Peso { get; set; }

    public decimal? Bultos { get; set; }

    public int MovimientoVacio { get; set; }

    public string SelloOriginal { get; set; } = null!;

    public string SelloReemplazado { get; set; } = null!;

    public int IdTipoDivision { get; set; }

    public int IdTipoUnidad { get; set; }

    public string OrdenEmbarque { get; set; } = null!;

    public string NumeroGuia { get; set; } = null!;

    public int IdConvenio { get; set; }

    public int IdTarifaDetalle { get; set; }

    public decimal? MontoPeajes { get; set; }

    public int TipoCarga { get; set; }

    public int IdPuenteSol { get; set; }

    public string TipoRemolque { get; set; } = null!;

    public int IdClasificacionmov { get; set; }

    public int IdTipoRemolque { get; set; }

    public int NoEjes { get; set; }

    public int Kilometros { get; set; }

    public string NumFolio { get; set; } = null!;

    public int EstatusSac { get; set; }

    public int IdSolicitudSac { get; set; }

    public int Consecutivo { get; set; }

    public int IdPlazaOrigen { get; set; }

    public int IdPlazaDestino { get; set; }

    public int IdPedidoMaestro { get; set; }

    public virtual DespAgentead IdAgenteadNavigation { get; set; } = null!;

    public virtual TlocalClasificacionmov IdClasificacionmovNavigation { get; set; } = null!;

    public virtual TlocalConvenio IdConvenioNavigation { get; set; } = null!;

    public virtual TlocalLocalidad IdDestinoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario? IdModificoNavigation { get; set; }

    public virtual ComprasTipoMonedum? IdMonedaMovNavigation { get; set; }

    public virtual TlocalLocalidad IdOrigenNavigation { get; set; } = null!;

    public virtual DespPedidoMaestro IdPedidoMaestroNavigation { get; set; } = null!;

    public virtual TlocalPuente IdPuenteNavigation { get; set; } = null!;

    public virtual TlocalPuente IdPuenteSolNavigation { get; set; } = null!;

    public virtual TlocalSolicitudDivision IdTipoDivisionNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum? IdTipoMonedaNavigation { get; set; }

    public virtual TlocalTipomov IdTipoMovimientoNavigation { get; set; } = null!;

    public virtual TlocalSolicitudTipoUnidad IdTipoRemolqueNavigation { get; set; } = null!;

    public virtual TlocalSolicitudTipoUnidad IdTipoUnidadNavigation { get; set; } = null!;

    public virtual TlocalTransfcobranza IdTransferenciaNavigation { get; set; } = null!;

    public virtual TlocalTipocarga TipoCargaNavigation { get; set; } = null!;

    public virtual ICollection<TlocalCartaporte> TlocalCartaportes { get; set; } = new List<TlocalCartaporte>();

    public virtual ICollection<TlocalMovCargoCte> TlocalMovCargoCtes { get; set; } = new List<TlocalMovCargoCte>();

    public virtual ICollection<TlocalMovCargoOp> TlocalMovCargoOps { get; set; } = new List<TlocalMovCargoOp>();

    public virtual TraficoGuium? TraficoGuium { get; set; }

    public virtual ICollection<TlocalAsignacion> IdSolasigns { get; set; } = new List<TlocalAsignacion>();
}
