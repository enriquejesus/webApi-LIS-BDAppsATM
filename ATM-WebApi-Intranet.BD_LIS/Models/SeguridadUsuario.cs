using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadUsuario
{
    public string IdUsuario { get; set; } = null!;

    public string IdGrupo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Password { get; set; } = null!;

    public DateTime? FechaAcceso { get; set; }

    public DateTime? HoraAcceso { get; set; }

    public string Terminal { get; set; } = null!;

    public int IdArea { get; set; }

    public string Status { get; set; } = null!;

    public string Coneccion { get; set; } = null!;

    public int? PlazaEmisora { get; set; }

    public string? Monitorear { get; set; }

    public string? SimIndicador { get; set; }

    public int? IdPersonal { get; set; }

    public int? IdFlota { get; set; }

    public DateTime FechaModifpassw { get; set; }

    public int ModifPassw { get; set; }

    public int ShowIndicLlantas { get; set; }

    public int IdGrupodevision { get; set; }

    public int? IdCaja { get; set; }

    public int? IdTipoOperacion { get; set; }

    public int EditMfv { get; set; }

    public virtual ICollection<AlarmaUsuario> AlarmaUsuarios { get; set; } = new List<AlarmaUsuario>();

    public virtual ICollection<AlmacenRegEvalProveedor> AlmacenRegEvalProveedorIdIngresoNavigations { get; set; } = new List<AlmacenRegEvalProveedor>();

    public virtual ICollection<AlmacenRegEvalProveedor> AlmacenRegEvalProveedorIdModificoNavigations { get; set; } = new List<AlmacenRegEvalProveedor>();

    public virtual ICollection<BancoCheque> BancoCheques { get; set; } = new List<BancoCheque>();

    public virtual ICollection<BancoEnvioComprobante> BancoEnvioComprobantes { get; set; } = new List<BancoEnvioComprobante>();

    public virtual ICollection<CCajasUsuario> CCajasUsuarios { get; set; } = new List<CCajasUsuario>();

    public virtual ICollection<CTransferenciasCaja> CTransferenciasCajas { get; set; } = new List<CTransferenciasCaja>();

    public virtual ICollection<Cliente> ClienteIdIngresoNavigations { get; set; } = new List<Cliente>();

    public virtual ICollection<Cliente> ClienteIdModificoNavigations { get; set; } = new List<Cliente>();

    public virtual ICollection<Companium> CompaniumIdIngresoNavigations { get; set; } = new List<Companium>();

    public virtual ICollection<Companium> CompaniumIdModificoNavigations { get; set; } = new List<Companium>();

    public virtual ICollection<ComprasAutorizacionNivelesUsuario> ComprasAutorizacionNivelesUsuarios { get; set; } = new List<ComprasAutorizacionNivelesUsuario>();

    public virtual ICollection<ComprasOrdenAutorizacione> ComprasOrdenAutorizaciones { get; set; } = new List<ComprasOrdenAutorizacione>();

    public virtual ICollection<ConsCorridum> ConsCorrida { get; set; } = new List<ConsCorridum>();

    public virtual ICollection<ConsEmbarqueforaneo> ConsEmbarqueforaneoIdIngresoNavigations { get; set; } = new List<ConsEmbarqueforaneo>();

    public virtual ICollection<ConsEmbarqueforaneo> ConsEmbarqueforaneoIdModificoNavigations { get; set; } = new List<ConsEmbarqueforaneo>();

    public virtual ICollection<ConsEmbarquelocal> ConsEmbarquelocalIdIngresoNavigations { get; set; } = new List<ConsEmbarquelocal>();

    public virtual ICollection<ConsEmbarquelocal> ConsEmbarquelocalIdModificoNavigations { get; set; } = new List<ConsEmbarquelocal>();

    public virtual ICollection<ConsFactura> ConsFacturaIdIngresoNavigations { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsFactura> ConsFacturaIdModificoNavigations { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsSeguimientosolicitud> ConsSeguimientosolicituds { get; set; } = new List<ConsSeguimientosolicitud>();

    public virtual ICollection<ConsSolicitud> ConsSolicitudIdIngresoNavigations { get; set; } = new List<ConsSolicitud>();

    public virtual ICollection<ConsSolicitud> ConsSolicitudIdModificoNavigations { get; set; } = new List<ConsSolicitud>();

    public virtual ICollection<ContConfigcontabledetAnchocol> ContConfigcontabledetAnchocols { get; set; } = new List<ContConfigcontabledetAnchocol>();

    public virtual ICollection<CxpProveedorExpediente> CxpProveedorExpedientes { get; set; } = new List<CxpProveedorExpediente>();

    public virtual ICollection<CxpRegistroEvalProveedor> CxpRegistroEvalProveedorIdIngresoNavigations { get; set; } = new List<CxpRegistroEvalProveedor>();

    public virtual ICollection<CxpRegistroEvalProveedor> CxpRegistroEvalProveedorIdModificoNavigations { get; set; } = new List<CxpRegistroEvalProveedor>();

    public virtual ICollection<DespAntenatransponder> DespAntenatransponderIdIngresoNavigations { get; set; } = new List<DespAntenatransponder>();

    public virtual ICollection<DespAntenatransponder> DespAntenatransponderIdModificoNavigations { get; set; } = new List<DespAntenatransponder>();

    public virtual ICollection<DespAsignacion> DespAsignacions { get; set; } = new List<DespAsignacion>();

    public virtual ICollection<DespConvenioAnticipo> DespConvenioAnticipoIdIngresoNavigations { get; set; } = new List<DespConvenioAnticipo>();

    public virtual ICollection<DespConvenioAnticipo> DespConvenioAnticipoIdModificoNavigations { get; set; } = new List<DespConvenioAnticipo>();

    public virtual ICollection<DespEvidencium> DespEvidenciumIdAutorizoNavigations { get; set; } = new List<DespEvidencium>();

    public virtual ICollection<DespEvidencium> DespEvidenciumIdIngresoNavigations { get; set; } = new List<DespEvidencium>();

    public virtual ICollection<DespEvidencium> DespEvidenciumIdModificoNavigations { get; set; } = new List<DespEvidencium>();

    public virtual ICollection<DespPedidoseguimiento> DespPedidoseguimientos { get; set; } = new List<DespPedidoseguimiento>();

    public virtual ICollection<DespRelrutaremdest> DespRelrutaremdestIdIngresoNavigations { get; set; } = new List<DespRelrutaremdest>();

    public virtual ICollection<DespRelrutaremdest> DespRelrutaremdestIdModificoNavigations { get; set; } = new List<DespRelrutaremdest>();

    public virtual ICollection<DespThermocomb> DespThermocombs { get; set; } = new List<DespThermocomb>();

    public virtual ICollection<DespTipoevidencium> DespTipoevidenciumIdIngresoNavigations { get; set; } = new List<DespTipoevidencium>();

    public virtual ICollection<DespTipoevidencium> DespTipoevidenciumIdModificoNavigations { get; set; } = new List<DespTipoevidencium>();

    public virtual ICollection<EtiquetaConfigurable> EtiquetaConfigurableIdIngresoNavigations { get; set; } = new List<EtiquetaConfigurable>();

    public virtual ICollection<EtiquetaConfigurable> EtiquetaConfigurableIdModificoNavigations { get; set; } = new List<EtiquetaConfigurable>();

    public virtual ICollection<Factura> FacturaIdIngresoNavigations { get; set; } = new List<Factura>();

    public virtual ICollection<Factura> FacturaIdModificoNavigations { get; set; } = new List<Factura>();

    public virtual ICollection<FacturaSeguimiento> FacturaSeguimientos { get; set; } = new List<FacturaSeguimiento>();

    public virtual ICollection<FiltroPantalla> FiltroPantallas { get; set; } = new List<FiltroPantalla>();

    public virtual ICollection<GeneralHistorychangeprocess> GeneralHistorychangeprocesses { get; set; } = new List<GeneralHistorychangeprocess>();

    public virtual ICollection<GeneralLayoutsgrid> GeneralLayoutsgrids { get; set; } = new List<GeneralLayoutsgrid>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual SeguridadGrupo IdGrupoNavigation { get; set; } = null!;

    public virtual SeguridadGrupodevision IdGrupodevisionNavigation { get; set; } = null!;

    public virtual ICollection<LlantasRevision> LlantasRevisions { get; set; } = new List<LlantasRevision>();

    public virtual ICollection<MttoOrdenParte> MttoOrdenParteIdIngresoNavigations { get; set; } = new List<MttoOrdenParte>();

    public virtual ICollection<MttoOrdenParte> MttoOrdenParteIdModificoNavigations { get; set; } = new List<MttoOrdenParte>();

    public virtual ICollection<MttoOstesCausaLib> MttoOstesCausaLibs { get; set; } = new List<MttoOstesCausaLib>();

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();

    public virtual ICollection<PersonalContratacion> PersonalContratacionIdIngresoNavigations { get; set; } = new List<PersonalContratacion>();

    public virtual ICollection<PersonalContratacion> PersonalContratacionIdModificoNavigations { get; set; } = new List<PersonalContratacion>();

    public virtual ICollection<PersonalFormacion> PersonalFormacionIdIngresoNavigations { get; set; } = new List<PersonalFormacion>();

    public virtual ICollection<PersonalFormacion> PersonalFormacionIdModificoNavigations { get; set; } = new List<PersonalFormacion>();

    public virtual ICollection<PersonalTipoformacion> PersonalTipoformacionIdIngresoNavigations { get; set; } = new List<PersonalTipoformacion>();

    public virtual ICollection<PersonalTipoformacion> PersonalTipoformacionIdModificoNavigations { get; set; } = new List<PersonalTipoformacion>();

    public virtual ICollection<PersonalTipoperfil> PersonalTipoperfilIdIngresoNavigations { get; set; } = new List<PersonalTipoperfil>();

    public virtual ICollection<PersonalTipoperfil> PersonalTipoperfilIdModificoNavigations { get; set; } = new List<PersonalTipoperfil>();

    public virtual TraficoPlaza? PlazaEmisoraNavigation { get; set; }

    public virtual ICollection<ReclamoIave> ReclamoIaves { get; set; } = new List<ReclamoIave>();

    public virtual ICollection<RhoConcepto> RhoConceptoIdIngresoNavigations { get; set; } = new List<RhoConcepto>();

    public virtual ICollection<RhoConcepto> RhoConceptoIdModificoNavigations { get; set; } = new List<RhoConcepto>();

    public virtual ICollection<RhoCurso> RhoCursoIdIngresoNavigations { get; set; } = new List<RhoCurso>();

    public virtual ICollection<RhoCurso> RhoCursoIdModificoNavigations { get; set; } = new List<RhoCurso>();

    public virtual ICollection<RhoCursoinstitucion> RhoCursoinstitucionIdIngresoNavigations { get; set; } = new List<RhoCursoinstitucion>();

    public virtual ICollection<RhoCursoinstitucion> RhoCursoinstitucionIdModificoNavigations { get; set; } = new List<RhoCursoinstitucion>();

    public virtual ICollection<RhoCursotipo> RhoCursotipoIdIngresoNavigations { get; set; } = new List<RhoCursotipo>();

    public virtual ICollection<RhoCursotipo> RhoCursotipoIdModificoNavigations { get; set; } = new List<RhoCursotipo>();

    public virtual ICollection<RhoEmbargo> RhoEmbargoIdIngresoNavigations { get; set; } = new List<RhoEmbargo>();

    public virtual ICollection<RhoEmbargo> RhoEmbargoIdModificoNavigations { get; set; } = new List<RhoEmbargo>();

    public virtual ICollection<RhoEvento> RhoEventoIdIngresoNavigations { get; set; } = new List<RhoEvento>();

    public virtual ICollection<RhoEvento> RhoEventoIdModificoNavigations { get; set; } = new List<RhoEvento>();

    public virtual ICollection<RhoExamenmedico> RhoExamenmedicoIdIngresoNavigations { get; set; } = new List<RhoExamenmedico>();

    public virtual ICollection<RhoExamenmedico> RhoExamenmedicoIdModificoNavigations { get; set; } = new List<RhoExamenmedico>();

    public virtual ICollection<RhoPlancarrera> RhoPlancarreraIdIngresoNavigations { get; set; } = new List<RhoPlancarrera>();

    public virtual ICollection<RhoPlancarrera> RhoPlancarreraIdModificoNavigations { get; set; } = new List<RhoPlancarrera>();

    public virtual ICollection<RhoPlancarreraNivele> RhoPlancarreraNiveleIdIngresoNavigations { get; set; } = new List<RhoPlancarreraNivele>();

    public virtual ICollection<RhoPlancarreraNivele> RhoPlancarreraNiveleIdModificoNavigations { get; set; } = new List<RhoPlancarreraNivele>();

    public virtual ICollection<RhoPlancarreraPersonal> RhoPlancarreraPersonalIdIngresoNavigations { get; set; } = new List<RhoPlancarreraPersonal>();

    public virtual ICollection<RhoPlancarreraPersonal> RhoPlancarreraPersonalIdModificoNavigations { get; set; } = new List<RhoPlancarreraPersonal>();

    public virtual ICollection<RhoTipoEvento> RhoTipoEventoIdIngresoNavigations { get; set; } = new List<RhoTipoEvento>();

    public virtual ICollection<RhoTipoEvento> RhoTipoEventoIdModificoNavigations { get; set; } = new List<RhoTipoEvento>();

    public virtual ICollection<RhoTipoexamenmedico> RhoTipoexamenmedicoIdIngresoNavigations { get; set; } = new List<RhoTipoexamenmedico>();

    public virtual ICollection<RhoTipoexamenmedico> RhoTipoexamenmedicoIdModificoNavigations { get; set; } = new List<RhoTipoexamenmedico>();

    public virtual ICollection<SacUsuario> SacUsuarios { get; set; } = new List<SacUsuario>();

    public virtual ICollection<Sectore> Sectores { get; set; } = new List<Sectore>();

    public virtual ICollection<SeguridadEvaluacionop> SeguridadEvaluacionopUsuarioCanceloNavigations { get; set; } = new List<SeguridadEvaluacionop>();

    public virtual ICollection<SeguridadEvaluacionop> SeguridadEvaluacionopUsuarioConfirmoNavigations { get; set; } = new List<SeguridadEvaluacionop>();

    public virtual ICollection<SeguridadEvaluacionop> SeguridadEvaluacionopUsuarioIngresoNavigations { get; set; } = new List<SeguridadEvaluacionop>();

    public virtual ICollection<SeguridadLicenciamiento> SeguridadLicenciamientos { get; set; } = new List<SeguridadLicenciamiento>();

    public virtual ICollection<SeguridadPasshist> SeguridadPasshists { get; set; } = new List<SeguridadPasshist>();

    public virtual ICollection<SeguridadUsuarioAcceso> SeguridadUsuarioAccesos { get; set; } = new List<SeguridadUsuarioAcceso>();

    public virtual ICollection<SeguridadUsuariosPreferencia> SeguridadUsuariosPreferencia { get; set; } = new List<SeguridadUsuariosPreferencia>();

    public virtual ICollection<Subflota> Subflota { get; set; } = new List<Subflota>();

    public virtual ICollection<TlocalAsignacion> TlocalAsignacionIdIngresoNavigations { get; set; } = new List<TlocalAsignacion>();

    public virtual ICollection<TlocalAsignacion> TlocalAsignacionIdModificoNavigations { get; set; } = new List<TlocalAsignacion>();

    public virtual ICollection<TlocalAsignacionmov> TlocalAsignacionmovs { get; set; } = new List<TlocalAsignacionmov>();

    public virtual ICollection<TlocalEntrega> TlocalEntregaIdIngresoNavigations { get; set; } = new List<TlocalEntrega>();

    public virtual ICollection<TlocalEntrega> TlocalEntregaIdModificoNavigations { get; set; } = new List<TlocalEntrega>();

    public virtual ICollection<TlocalGasto> TlocalGastoIdIngresoNavigations { get; set; } = new List<TlocalGasto>();

    public virtual ICollection<TlocalGasto> TlocalGastoIdModificoNavigations { get; set; } = new List<TlocalGasto>();

    public virtual ICollection<TlocalMovCargoCte> TlocalMovCargoCteIdIngresoNavigations { get; set; } = new List<TlocalMovCargoCte>();

    public virtual ICollection<TlocalMovCargoCte> TlocalMovCargoCteIdModificoNavigations { get; set; } = new List<TlocalMovCargoCte>();

    public virtual ICollection<TlocalMovCargoOp> TlocalMovCargoOpIdIngresoNavigations { get; set; } = new List<TlocalMovCargoOp>();

    public virtual ICollection<TlocalMovCargoOp> TlocalMovCargoOpIdModificoNavigations { get; set; } = new List<TlocalMovCargoOp>();

    public virtual ICollection<TlocalMovimiento> TlocalMovimientoIdIngresoNavigations { get; set; } = new List<TlocalMovimiento>();

    public virtual ICollection<TlocalMovimiento> TlocalMovimientoIdModificoNavigations { get; set; } = new List<TlocalMovimiento>();

    public virtual ICollection<TlocalNomina> TlocalNominas { get; set; } = new List<TlocalNomina>();

    public virtual ICollection<TlocalObsmovimiento> TlocalObsmovimientos { get; set; } = new List<TlocalObsmovimiento>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicitudIdIngresoNavigations { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicitudIdModificoNavigations { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalTipoServicio> TlocalTipoServicioIdIngresoNavigations { get; set; } = new List<TlocalTipoServicio>();

    public virtual ICollection<TlocalTipoServicio> TlocalTipoServicioIdModificoNavigations { get; set; } = new List<TlocalTipoServicio>();

    public virtual ICollection<TlocalTransfcobranza> TlocalTransfcobranzaIdIngresoNavigations { get; set; } = new List<TlocalTransfcobranza>();

    public virtual ICollection<TlocalTransfcobranza> TlocalTransfcobranzaIdModificoNavigations { get; set; } = new List<TlocalTransfcobranza>();

    public virtual ICollection<TraficoAnticipo> TraficoAnticipos { get; set; } = new List<TraficoAnticipo>();

    public virtual ICollection<TraficoClienteExtCred> TraficoClienteExtCreds { get; set; } = new List<TraficoClienteExtCred>();

    public virtual ICollection<TraficoFacturaIave> TraficoFacturaIaves { get; set; } = new List<TraficoFacturaIave>();

    public virtual ICollection<TraficoGasoProveedor> TraficoGasoProveedors { get; set; } = new List<TraficoGasoProveedor>();

    public virtual ICollection<TraficoGasoRutum> TraficoGasoRuta { get; set; } = new List<TraficoGasoRutum>();

    public virtual ICollection<TraficoProductoGrupo> TraficoProductoGrupoIdIngresoNavigations { get; set; } = new List<TraficoProductoGrupo>();

    public virtual ICollection<TraficoProductoGrupo> TraficoProductoGrupoIdModificoNavigations { get; set; } = new List<TraficoProductoGrupo>();

    public virtual ICollection<TraficoViaje> TraficoViajeUserModiFrFinNavigations { get; set; } = new List<TraficoViaje>();

    public virtual ICollection<TraficoViaje> TraficoViajeUserModiFrInicioNavigations { get; set; } = new List<TraficoViaje>();

    public virtual ICollection<Transferencium> TransferenciumIdIngresoNavigations { get; set; } = new List<Transferencium>();

    public virtual ICollection<Transferencium> TransferenciumIdModificoNavigations { get; set; } = new List<Transferencium>();

    public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();

    public virtual ICollection<VistaUsuario1> VistaUsuario1s { get; set; } = new List<VistaUsuario1>();

    public virtual ICollection<GeneralArea> IdAreas { get; set; } = new List<GeneralArea>();
}
