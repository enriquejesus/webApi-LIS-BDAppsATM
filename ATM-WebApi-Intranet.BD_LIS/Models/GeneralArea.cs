using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralArea
{
    public int IdArea { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Ciudad { get; set; }

    public string? Estado { get; set; }

    public string? Cp { get; set; }

    public string? Telefono { get; set; }

    public string? Fax { get; set; }

    public int? ConsecutivoPoliza { get; set; }

    public int? Areacont { get; set; }

    public int? Idcia { get; set; }

    public int? Idsuc { get; set; }

    public decimal? Montosm { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public string? Activa { get; set; }

    public int IdRazon { get; set; }

    public string Segmento { get; set; } = null!;

    public string Nombrecorto { get; set; } = null!;

    public int IdNivel1 { get; set; }

    public int IdNivel2 { get; set; }

    public int IdNivel4 { get; set; }

    public int IdNivel5 { get; set; }

    public int IdNivel6 { get; set; }

    public int? IdPais { get; set; }

    public int EsEmpresa { get; set; }

    public int IdCompania { get; set; }

    public int? IdPlazaTarifa { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdSerieguia { get; set; }

    public int? DiferenciaHoraria { get; set; }

    public int DifHorario { get; set; }

    public virtual ICollection<CCaja> CCajaIdAreaNavigations { get; set; } = new List<CCaja>();

    public virtual ICollection<CCaja> CCajaIdAreapagobancoNavigations { get; set; } = new List<CCaja>();

    public virtual ICollection<ComprasOrdenAutorizacione> ComprasOrdenAutorizaciones { get; set; } = new List<ComprasOrdenAutorizacione>();

    public virtual ConsArea? ConsAreaIdAreaNavigation { get; set; }

    public virtual ICollection<ConsArea> ConsAreaIdAreaOrigenforaneoNavigations { get; set; } = new List<ConsArea>();

    public virtual ICollection<ConsEmbarqueforaneo> ConsEmbarqueforaneoIdAreaDestinoforaneoNavigations { get; set; } = new List<ConsEmbarqueforaneo>();

    public virtual ICollection<ConsEmbarqueforaneo> ConsEmbarqueforaneoIdAreaNavigations { get; set; } = new List<ConsEmbarqueforaneo>();

    public virtual ICollection<ConsEmbarqueforaneo> ConsEmbarqueforaneoIdAreaOrigenforaneoNavigations { get; set; } = new List<ConsEmbarqueforaneo>();

    public virtual ICollection<ConsEmbarquelocal> ConsEmbarquelocals { get; set; } = new List<ConsEmbarquelocal>();

    public virtual ICollection<ConsFactura> ConsFacturaIdAreacobranzaNavigations { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsFactura> ConsFacturaIdAreaconsolidadoNavigations { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsFactura> ConsFacturaIdSucursalposicionNavigations { get; set; } = new List<ConsFactura>();

    public virtual ConsParametro? ConsParametro { get; set; }

    public virtual ICollection<ConsRecepcionpago> ConsRecepcionpagos { get; set; } = new List<ConsRecepcionpago>();

    public virtual ICollection<ConsRecorrido> ConsRecorridoIdSucursaldestinoNavigations { get; set; } = new List<ConsRecorrido>();

    public virtual ICollection<ConsRecorrido> ConsRecorridoIdSucursalorigenNavigations { get; set; } = new List<ConsRecorrido>();

    public virtual ICollection<ConsRecorridodet> ConsRecorridodetIdSucursaldestinoNavigations { get; set; } = new List<ConsRecorridodet>();

    public virtual ICollection<ConsRecorridodet> ConsRecorridodetIdSucursalorigenNavigations { get; set; } = new List<ConsRecorridodet>();

    public virtual ICollection<ConsSolicitud> ConsSolicitudIdAreaNavigations { get; set; } = new List<ConsSolicitud>();

    public virtual ICollection<ConsSolicitud> ConsSolicitudIdSucursaldestinoNavigations { get; set; } = new List<ConsSolicitud>();

    public virtual ICollection<ConsSolicitud> ConsSolicitudIdSucursalorigenNavigations { get; set; } = new List<ConsSolicitud>();

    public virtual ICollection<ConsSolicitud> ConsSolicitudIdSucursalposicionNavigations { get; set; } = new List<ConsSolicitud>();

    public virtual ICollection<ConsSolicitudtrayecto> ConsSolicitudtrayectoIdSucursalbajarprogNavigations { get; set; } = new List<ConsSolicitudtrayecto>();

    public virtual ICollection<ConsSolicitudtrayecto> ConsSolicitudtrayectoIdSucursalbajarrealNavigations { get; set; } = new List<ConsSolicitudtrayecto>();

    public virtual ICollection<ConsSolicitudtrayecto> ConsSolicitudtrayectoIdSucursalsubirprogNavigations { get; set; } = new List<ConsSolicitudtrayecto>();

    public virtual ICollection<ConsSolicitudtrayecto> ConsSolicitudtrayectoIdSucursalsubirrealNavigations { get; set; } = new List<ConsSolicitudtrayecto>();

    public virtual ICollection<ConsSucursalplaza> ConsSucursalplazas { get; set; } = new List<ConsSucursalplaza>();

    public virtual ICollection<ConsTarifaadicional> ConsTarifaadicionalIdAreaDestinoNavigations { get; set; } = new List<ConsTarifaadicional>();

    public virtual ICollection<ConsTarifaadicional> ConsTarifaadicionalIdAreaOrigenNavigations { get; set; } = new List<ConsTarifaadicional>();

    public virtual ICollection<ConsTarifaforaneo> ConsTarifaforaneoIdAreaDestinoforaneoNavigations { get; set; } = new List<ConsTarifaforaneo>();

    public virtual ICollection<ConsTarifaforaneo> ConsTarifaforaneoIdAreaOrigenforaneoNavigations { get; set; } = new List<ConsTarifaforaneo>();

    public virtual ICollection<ConsTarifaforaneodestino> ConsTarifaforaneodestinos { get; set; } = new List<ConsTarifaforaneodestino>();

    public virtual ICollection<ConsTarifalocal> ConsTarifalocals { get; set; } = new List<ConsTarifalocal>();

    public virtual ICollection<ConsTrayecto> ConsTrayectoIdSucursaldestinoNavigations { get; set; } = new List<ConsTrayecto>();

    public virtual ICollection<ConsTrayecto> ConsTrayectoIdSucursalorigenNavigations { get; set; } = new List<ConsTrayecto>();

    public virtual ICollection<ConsTrayectodet> ConsTrayectodetIdSucursalbajaNavigations { get; set; } = new List<ConsTrayectodet>();

    public virtual ICollection<ConsTrayectodet> ConsTrayectodetIdSucursalsubeNavigations { get; set; } = new List<ConsTrayectodet>();

    public virtual ICollection<ContCatalogoCuentasRegiman> ContCatalogoCuentasRegimen { get; set; } = new List<ContCatalogoCuentasRegiman>();

    public virtual ICollection<ContPolizaSeries> ContPolizaSeries { get; set; } = new List<ContPolizaSeries>();

    public virtual ICollection<ContPoliza> ContPolizas { get; set; } = new List<ContPoliza>();

    public virtual ICollection<CxpParametro> CxpParametros { get; set; } = new List<CxpParametro>();

    public virtual ICollection<CxpSolcheque> CxpSolcheques { get; set; } = new List<CxpSolcheque>();

    public virtual ICollection<DespAsignacion> DespAsignacions { get; set; } = new List<DespAsignacion>();

    public virtual ICollection<DespEstacione> DespEstaciones { get; set; } = new List<DespEstacione>();

    public virtual DespParametro? DespParametro { get; set; }

    public virtual ICollection<DespRegReseteo> DespRegReseteos { get; set; } = new List<DespRegReseteo>();

    public virtual ICollection<DespSeguimientoAsignacion> DespSeguimientoAsignacions { get; set; } = new List<DespSeguimientoAsignacion>();

    public virtual ICollection<Factura> FacturaIdAreacobranzaNavigations { get; set; } = new List<Factura>();

    public virtual ICollection<Factura> FacturaIdAreaelaboracionNavigations { get; set; } = new List<Factura>();

    public virtual ICollection<GeneralDepartamento> GeneralDepartamentos { get; set; } = new List<GeneralDepartamento>();

    public virtual GeneralNivelesArea? GeneralNivelesArea { get; set; }

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual GeneralNivel1 IdNivel1Navigation { get; set; } = null!;

    public virtual GeneralNivel2 IdNivel2Navigation { get; set; } = null!;

    public virtual GeneralNivel4 IdNivel4Navigation { get; set; } = null!;

    public virtual GeneralNivel5 IdNivel5Navigation { get; set; } = null!;

    public virtual GeneralNivel6 IdNivel6Navigation { get; set; } = null!;

    public virtual GeneralPai? IdPaisNavigation { get; set; }

    public virtual ComprasRazonSocial IdRazonNavigation { get; set; } = null!;

    public virtual ICollection<MttoEntradum> MttoEntrada { get; set; } = new List<MttoEntradum>();

    public virtual ICollection<MttoExpressUnidad> MttoExpressUnidads { get; set; } = new List<MttoExpressUnidad>();

    public virtual ICollection<MttoRecepcion> MttoRecepcions { get; set; } = new List<MttoRecepcion>();

    public virtual ICollection<MttoRepoper> MttoRepopers { get; set; } = new List<MttoRepoper>();

    public virtual ICollection<RhoConcepto> RhoConceptos { get; set; } = new List<RhoConcepto>();

    public virtual ICollection<RhoCuotaExtraordinarium> RhoCuotaExtraordinaria { get; set; } = new List<RhoCuotaExtraordinarium>();

    public virtual ICollection<RhoEmbargo> RhoEmbargoes { get; set; } = new List<RhoEmbargo>();

    public virtual ICollection<RhoEvento> RhoEventos { get; set; } = new List<RhoEvento>();

    public virtual RhoParametro? RhoParametro { get; set; }

    public virtual ICollection<RhoPersonalAdeudo> RhoPersonalAdeudos { get; set; } = new List<RhoPersonalAdeudo>();

    public virtual ICollection<RhoPrestamo> RhoPrestamos { get; set; } = new List<RhoPrestamo>();

    public virtual ICollection<SeguridadGrupodevisiondet> SeguridadGrupodevisiondets { get; set; } = new List<SeguridadGrupodevisiondet>();

    public virtual ICollection<SeguridadUsuarioAcceso> SeguridadUsuarioAccesos { get; set; } = new List<SeguridadUsuarioAcceso>();

    public virtual ICollection<SeguridadUsuario> SeguridadUsuarios { get; set; } = new List<SeguridadUsuario>();

    public virtual ICollection<TlocalCartaporteOtro> TlocalCartaporteOtros { get; set; } = new List<TlocalCartaporteOtro>();

    public virtual ICollection<TlocalCartaporte> TlocalCartaportes { get; set; } = new List<TlocalCartaporte>();

    public virtual ICollection<TlocalDistancia> TlocalDistancia { get; set; } = new List<TlocalDistancia>();

    public virtual ICollection<TlocalEntrega> TlocalEntregas { get; set; } = new List<TlocalEntrega>();

    public virtual ICollection<TlocalLocalidad> TlocalLocalidads { get; set; } = new List<TlocalLocalidad>();

    public virtual TlocalParametro? TlocalParametro { get; set; }

    public virtual ICollection<TlocalPuente> TlocalPuentes { get; set; } = new List<TlocalPuente>();

    public virtual ICollection<TlocalRenglonCartaporte> TlocalRenglonCartaportes { get; set; } = new List<TlocalRenglonCartaporte>();

    public virtual ICollection<TlocalSerieCp> TlocalSerieCps { get; set; } = new List<TlocalSerieCp>();

    public virtual ICollection<TlocalTarifa> TlocalTarifas { get; set; } = new List<TlocalTarifa>();

    public virtual ICollection<TlocalTransfcobranza> TlocalTransfcobranzaIdAreaCobranzaNavigations { get; set; } = new List<TlocalTransfcobranza>();

    public virtual ICollection<TlocalTransfcobranza> TlocalTransfcobranzaIdAreaNavigations { get; set; } = new List<TlocalTransfcobranza>();

    public virtual ICollection<TraficoAnticipo> TraficoAnticipos { get; set; } = new List<TraficoAnticipo>();

    public virtual ICollection<TraficoCartaCobro> TraficoCartaCobros { get; set; } = new List<TraficoCartaCobro>();

    public virtual ICollection<TraficoCasetaFact> TraficoCasetaFacts { get; set; } = new List<TraficoCasetaFact>();

    public virtual ICollection<TraficoComp> TraficoCompIdAreaNavigations { get; set; } = new List<TraficoComp>();

    public virtual ICollection<TraficoComp> TraficoCompIdAreapagoNavigations { get; set; } = new List<TraficoComp>();

    public virtual ICollection<TraficoConciliacionVale> TraficoConciliacionVales { get; set; } = new List<TraficoConciliacionVale>();

    public virtual ICollection<TraficoConvenio> TraficoConvenios { get; set; } = new List<TraficoConvenio>();

    public virtual ICollection<TraficoDeposito> TraficoDepositos { get; set; } = new List<TraficoDeposito>();

    public virtual ICollection<TraficoGuium> TraficoGuia { get; set; } = new List<TraficoGuium>();

    public virtual ICollection<TraficoIncentivoKm> TraficoIncentivoKms { get; set; } = new List<TraficoIncentivoKm>();

    public virtual ICollection<TraficoLiquidacion> TraficoLiquidacionIdAreaNavigations { get; set; } = new List<TraficoLiquidacion>();

    public virtual ICollection<TraficoLiquidacion> TraficoLiquidacionIdAreapagoNavigations { get; set; } = new List<TraficoLiquidacion>();

    public virtual ICollection<TraficoNotaCargo> TraficoNotaCargos { get; set; } = new List<TraficoNotaCargo>();

    public virtual TraficoParametro? TraficoParametro { get; set; }

    public virtual ICollection<TraficoRetroactivo> TraficoRetroactivos { get; set; } = new List<TraficoRetroactivo>();

    public virtual ICollection<TraficoSalario> TraficoSalarios { get; set; } = new List<TraficoSalario>();

    public virtual ICollection<TraficoSerieGuium> TraficoSerieGuia { get; set; } = new List<TraficoSerieGuium>();

    public virtual ICollection<TraficoViaje> TraficoViajes { get; set; } = new List<TraficoViaje>();

    public virtual ICollection<PersonalPersonal> IdPersonals { get; set; } = new List<PersonalPersonal>();

    public virtual ICollection<SeguridadUsuario> IdUsuarios { get; set; } = new List<SeguridadUsuario>();

    public virtual ICollection<GeneralTiposarea> TipoAreas { get; set; } = new List<GeneralTiposarea>();
}
