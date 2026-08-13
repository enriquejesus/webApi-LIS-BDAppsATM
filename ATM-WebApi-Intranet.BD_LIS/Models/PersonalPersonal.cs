using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalPersonal
{
    public int IdPersonal { get; set; }

    public byte[]? FotoPersonal { get; set; }

    public byte[]? FirmaPersonal { get; set; }

    public int IdCategoria { get; set; }

    public int? IdAreataller { get; set; }

    public int IdArea { get; set; }

    public int? IdDepto { get; set; }

    public int? CantHijos { get; set; }

    public int? StatusFoto { get; set; }

    public int? StatusFirma { get; set; }

    public int? PorcentRetDescuent { get; set; }

    public int KmsAcum { get; set; }

    public int? IdEmpresa { get; set; }

    public int? Tipousuario { get; set; }

    public DateTime? FechaNacimiento { get; set; }

    public DateTime? FechaSaleVac { get; set; }

    public DateTime? FechaRegresoVac { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FechaVenclicencia { get; set; }

    public DateTime? FechaVenctarjetaimss { get; set; }

    public DateTime? FechaVencpoliza { get; set; }

    public DateTime? FechaAntiguedad { get; set; }

    public DateTime? FechaBaja { get; set; }

    public DateTime? FechaVenclincencia { get; set; }

    public decimal? PolizaBenef1porcent { get; set; }

    public decimal? PolizaBenef2porcent { get; set; }

    public decimal? PolizaBenef3porcent { get; set; }

    public decimal? PolizaBenef4porcent { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public string? DescripcionEnfermedad { get; set; }

    public string? NivelEscolar { get; set; }

    public string? Experiencia { get; set; }

    public string? Rfc { get; set; }

    public string? Sar { get; set; }

    public string? Imss { get; set; }

    public string? NombreConyuge { get; set; }

    public string? PersonalAlias { get; set; }

    public string? NombreConyugue { get; set; }

    public string? NombrePadre { get; set; }

    public string? NombreMadre { get; set; }

    public string? FolioLicencia { get; set; }

    public string? TipoLicencia { get; set; }

    public string? Cp { get; set; }

    public string? ClinicaImss { get; set; }

    public string? DireccionClinicaimss { get; set; }

    public string? LugarNacimiento { get; set; }

    public string? Poliza { get; set; }

    public string? PolizaInciso { get; set; }

    public string? PolizaBenef1parentesco { get; set; }

    public string? PolizaBenef2 { get; set; }

    public string? PolizaBenef2parentesco { get; set; }

    public string? PolizaBenef1 { get; set; }

    public string? PolizaBenef3 { get; set; }

    public string? PolizaBenef3parentesco { get; set; }

    public string? PolizaBenef4 { get; set; }

    public string? PolizaBenef4parentesco { get; set; }

    public string? CtaBancoOper { get; set; }

    public string? TipoSangreOper { get; set; }

    public string? ObservacionesOper { get; set; }

    public string? Cuenta { get; set; }

    public string? IdIngreso2 { get; set; }

    public string? Poblacion { get; set; }

    public string? IdIngreso { get; set; }

    public string? Subcta { get; set; }

    public string? Subclasifconta { get; set; }

    public string? Curp { get; set; }

    public string? Sexo { get; set; }

    public string? EstadoCivil { get; set; }

    public string? EstadoSalud { get; set; }

    public string? TipoContrato { get; set; }

    public string TipoEmpleado { get; set; } = null!;

    public string? CausaAlta { get; set; }

    public string? Estado { get; set; }

    public string? CausaBaja { get; set; }

    public decimal Salariodiariointegrado { get; set; }

    public string? TallaUniforme { get; set; }

    public int? TallaZapato { get; set; }

    public string? NoTarjetaLlave { get; set; }

    public string? Email { get; set; }

    public int? AlertaThermoTemp { get; set; }

    public int? AlertaThermoComb { get; set; }

    public int IdEstacion { get; set; }

    public decimal VecesSalarioMinimo { get; set; }

    public int? IdTarjetaOp { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdCompania { get; set; }

    public string Supervisor { get; set; } = null!;

    public int IdRegimen { get; set; }

    public int IdJornada { get; set; }

    public int IdPeriodicidad { get; set; }

    public string? Calle { get; set; }

    public int? NoExterior { get; set; }

    public string? Colonia { get; set; }

    public string? Localidad { get; set; }

    public string? Referencia { get; set; }

    public string? Municipio { get; set; }

    public string? EstadoDir { get; set; }

    public string? Pais { get; set; }

    public int JefeFlota { get; set; }

    public int Liquidador { get; set; }

    public string? JfIniciales { get; set; }

    public string? CelularAsignado { get; set; }

    public string? Imei { get; set; }

    public string? UsuarioRoutech { get; set; }

    public string? PasswordRoutech { get; set; }

    public bool Procesado { get; set; }

    public int IndSubcontratado { get; set; }

    public string RfcEmpleador { get; set; } = null!;

    public int IdPersonalCompania { get; set; }

    public decimal MontoMaxAnticipo { get; set; }

    public int IdTipoContrato { get; set; }

    public int Sindicalizado { get; set; }

    public int? IdGenestado { get; set; }

    public int? IdPais { get; set; }

    public int? IdBancosat { get; set; }

    public string? SapPersonalCuenta { get; set; }

    public bool? SapPersonalCreado { get; set; }

    public DateTime? FechaReingreso { get; set; }

    public string? Visa { get; set; }

    public DateTime? FechaVencimientoVisa { get; set; }

    public string? Fast { get; set; }

    public DateTime? FechaVencimientoFast { get; set; }

    public DateTime? FechaUltExToxic { get; set; }

    public DateTime? FechaUltExToxic2 { get; set; }

    public string? Pasaporte { get; set; }

    public DateTime? FechaVencimientoPasaporte { get; set; }

    public string? GafeteUnico { get; set; }

    public DateTime? FechaVencimientoGafeteUnico { get; set; }

    public DateTime? FechaUltExamMedicoSct { get; set; }

    public int? IdCausaAlta { get; set; }

    public int? IdCausaBaja { get; set; }

    public DateTime? FechaVenclicencia2 { get; set; }

    public DateTime? FechaVenclicencia3 { get; set; }

    public string? FolioLicencia2 { get; set; }

    public string? FolioLicencia3 { get; set; }

    public string? TipoLicencia2 { get; set; }

    public string? TipoLicencia3 { get; set; }

    public decimal? SueldoDiario { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int IdContratacion { get; set; }

    public int IdNivelestudiomax { get; set; }

    public string? TelEmergencia { get; set; }

    public decimal? DomicilioLat { get; set; }

    public decimal? DomicilioLon { get; set; }

    public string? ComentariosPersonal { get; set; }

    public DateTime? FechaAlta { get; set; }

    public string? Sueldos { get; set; }

    public string? Viaticos { get; set; }

    public string? MovInterno { get; set; }

    public string? Estancias { get; set; }

    public string? Compensacion { get; set; }

    public string? DescIspt { get; set; }

    public string? DescInfonavit { get; set; }

    public string? DescCuotaSindc { get; set; }

    public string? PensionAlimen { get; set; }

    public decimal? PorcPensionAlime { get; set; }

    public int? IdConceptoSol { get; set; }

    public int? IdTipoOperacion { get; set; }

    public decimal ValorDescFijo { get; set; }

    public decimal PorcValeDespensa { get; set; }

    public int OperadorRenta { get; set; }

    public int AplicaExamen { get; set; }

    public string? NoIntCp { get; set; }

    public string? NoExtCp { get; set; }

    public int? IdColonia { get; set; }

    public int? IdLocalidad { get; set; }

    public int? IdMunicipio { get; set; }

    public string? Numregidtrib { get; set; }

    public int? IdTercero { get; set; }

    public int? IdRegimenFiscal { get; set; }

    public DateOnly? FechaIngresoSalario { get; set; }

    public DateOnly? FechaReingresoSalario { get; set; }

    public string? Tercero { get; set; }

    public virtual ICollection<ComprasAutorizacione> ComprasAutorizaciones { get; set; } = new List<ComprasAutorizacione>();

    public virtual ICollection<ComprasOrdenAutorizacione> ComprasOrdenAutorizaciones { get; set; } = new List<ComprasOrdenAutorizacione>();

    public virtual ICollection<ConsCorridum> ConsCorrida { get; set; } = new List<ConsCorridum>();

    public virtual ICollection<ConsEmbarqueforaneo> ConsEmbarqueforaneos { get; set; } = new List<ConsEmbarqueforaneo>();

    public virtual ICollection<ConsEmbarquelocal> ConsEmbarquelocals { get; set; } = new List<ConsEmbarquelocal>();

    public virtual ICollection<DespAsignacion> DespAsignacionIdOperador2Navigations { get; set; } = new List<DespAsignacion>();

    public virtual ICollection<DespAsignacion> DespAsignacionIdPersonalNavigations { get; set; } = new List<DespAsignacion>();

    public virtual ICollection<DespPedido> DespPedidoIdJefeflotaNavigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedido> DespPedidoIdOperador2Navigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedido> DespPedidoIdOperadorNavigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedido> DespPedidoIdResponsableNavigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedidoIncidencium> DespPedidoIncidencia { get; set; } = new List<DespPedidoIncidencium>();

    public virtual ICollection<DespPedidoRenglon> DespPedidoRenglons { get; set; } = new List<DespPedidoRenglon>();

    public virtual ICollection<DespRegReseteo> DespRegReseteos { get; set; } = new List<DespRegReseteo>();

    public virtual ICollection<DespThermocomb> DespThermocombs { get; set; } = new List<DespThermocomb>();

    public virtual GeneralDepartamento? GeneralDepartamento { get; set; }

    public virtual MttoAreataller? IdAreatallerNavigation { get; set; }

    public virtual PersonalCatalogoCategorium IdCategoriaNavigation { get; set; } = null!;

    public virtual PersonalCausasAltum? IdCausaAltaNavigation { get; set; }

    public virtual PersonalCausasBaja? IdCausaBajaNavigation { get; set; }

    public virtual SatColonia? IdColoniaNavigation { get; set; }

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual DespEstacione IdEstacionNavigation { get; set; } = null!;

    public virtual SatLocalidad? IdLocalidadNavigation { get; set; }

    public virtual SatMunicipio? IdMunicipioNavigation { get; set; }

    public virtual SatRegimenFiscal? IdRegimenFiscalNavigation { get; set; }

    public virtual TercerosTercero? IdTerceroNavigation { get; set; }

    public virtual PersonalTipoContrato IdTipoContratoNavigation { get; set; } = null!;

    public virtual ICollection<InventarioEntradum> InventarioEntradumIdAutorizoNavigations { get; set; } = new List<InventarioEntradum>();

    public virtual ICollection<InventarioEntradum> InventarioEntradumIdRecibioNavigations { get; set; } = new List<InventarioEntradum>();

    public virtual ICollection<LlantasTalacha> LlantasTalachas { get; set; } = new List<LlantasTalacha>();

    public virtual ICollection<MttoEntrega> MttoEntregas { get; set; } = new List<MttoEntrega>();

    public virtual ICollection<MttoExpressUnidad> MttoExpressUnidadIdOperadorNavigations { get; set; } = new List<MttoExpressUnidad>();

    public virtual ICollection<MttoExpressUnidad> MttoExpressUnidadIdSupervisoNavigations { get; set; } = new List<MttoExpressUnidad>();

    public virtual ICollection<MttoRecepcion> MttoRecepcionIdAutorizoNavigations { get; set; } = new List<MttoRecepcion>();

    public virtual ICollection<MttoRecepcion> MttoRecepcionIdOperadorNavigations { get; set; } = new List<MttoRecepcion>();

    public virtual ICollection<MttoRepoper> MttoRepoperIdOperadorNavigations { get; set; } = new List<MttoRepoper>();

    public virtual ICollection<MttoRepoper> MttoRepoperIdReportoNavigations { get; set; } = new List<MttoRepoper>();

    public virtual ICollection<MttoTiempoActividade> MttoTiempoActividades { get; set; } = new List<MttoTiempoActividade>();

    public virtual ICollection<PersonalContratacion> PersonalContratacions { get; set; } = new List<PersonalContratacion>();

    public virtual ICollection<PersonalDocumento> PersonalDocumentos { get; set; } = new List<PersonalDocumento>();

    public virtual ICollection<PersonalFormacion> PersonalFormacions { get; set; } = new List<PersonalFormacion>();

    public virtual ICollection<PersonalLicencia> PersonalLicencia { get; set; } = new List<PersonalLicencia>();

    public virtual ICollection<PersonalPerfil> PersonalPerfils { get; set; } = new List<PersonalPerfil>();

    public virtual ICollection<RhoConcepto> RhoConceptos { get; set; } = new List<RhoConcepto>();

    public virtual ICollection<RhoEmbargo> RhoEmbargoes { get; set; } = new List<RhoEmbargo>();

    public virtual ICollection<RhoEvento> RhoEventos { get; set; } = new List<RhoEvento>();

    public virtual ICollection<RhoExamenmedico> RhoExamenmedicos { get; set; } = new List<RhoExamenmedico>();

    public virtual ICollection<RhoPersonalAdeudo> RhoPersonalAdeudos { get; set; } = new List<RhoPersonalAdeudo>();

    public virtual ICollection<RhoPersonalSaldo> RhoPersonalSaldos { get; set; } = new List<RhoPersonalSaldo>();

    public virtual ICollection<RhoPlancarreraPersonal> RhoPlancarreraPersonals { get; set; } = new List<RhoPlancarreraPersonal>();

    public virtual ICollection<RhoPrestamo> RhoPrestamos { get; set; } = new List<RhoPrestamo>();

    public virtual ICollection<RoutechPedido> RoutechPedidos { get; set; } = new List<RoutechPedido>();

    public virtual ICollection<SeguridadEvaluacionop> SeguridadEvaluacionops { get; set; } = new List<SeguridadEvaluacionop>();

    public virtual TercerosOperadore? TercerosOperadore { get; set; }

    public virtual ICollection<TlocalMovimiento> TlocalMovimientos { get; set; } = new List<TlocalMovimiento>();

    public virtual ICollection<TraficoCombustible> TraficoCombustibles { get; set; } = new List<TraficoCombustible>();

    public virtual ICollection<TraficoGuium> TraficoGuiumIdCondujoNavigations { get; set; } = new List<TraficoGuium>();

    public virtual ICollection<TraficoGuium> TraficoGuiumIdPersonalNavigations { get; set; } = new List<TraficoGuium>();

    public virtual ICollection<TraficoSeguimientoCobranza> TraficoSeguimientoCobranzas { get; set; } = new List<TraficoSeguimientoCobranza>();

    public virtual ICollection<TraficoViaje> TraficoViajes { get; set; } = new List<TraficoViaje>();

    public virtual ICollection<GeneralArea> IdAreas { get; set; } = new List<GeneralArea>();

    public virtual ICollection<TraficoCliente> IdClientes { get; set; } = new List<TraficoCliente>();

    public virtual ICollection<PersonalCatalogoTurno> IdTurnos { get; set; } = new List<PersonalCatalogoTurno>();
}
