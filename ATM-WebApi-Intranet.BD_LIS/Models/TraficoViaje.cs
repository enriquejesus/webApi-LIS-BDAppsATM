using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoViaje
{
    public int IdArea { get; set; }

    public int NoViaje { get; set; }

    public int? IdConfiguracionviaje { get; set; }

    public int? IdSector { get; set; }

    public int? IdSubsector { get; set; }

    public int? IdAreaLiq { get; set; }

    public int? IdPersonal { get; set; }

    public int KmsCamionVacio { get; set; }

    public int KmsCamionLleno { get; set; }

    public int? KmsOperador { get; set; }

    public int KmsReal { get; set; }

    public int? NoLiquidacion { get; set; }

    public int? ViajeAnt { get; set; }

    public int? NoLiquidacionRend { get; set; }

    public int? HrsRealthermo1 { get; set; }

    public int? HrsRealthermo2 { get; set; }

    public decimal? PuntajeViaje { get; set; }

    public int IdRuta { get; set; }

    public int? NoEjesViaje { get; set; }

    public int? IdOperador2 { get; set; }

    public int? IdStatusUnidad { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdDestino { get; set; }

    public int? LiquidacionOperador2 { get; set; }

    public int? Cd1 { get; set; }

    public int? Cd2 { get; set; }

    public int? IdAreaLiq2 { get; set; }

    public int? IdDepto { get; set; }

    public DateTime? FechaViaje { get; set; }

    public DateTime? FechaFinViaje { get; set; }

    public DateTime? FechaRealViaje { get; set; }

    public DateTime? FechaRealFinViaje { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public DateTime? FProgIniViaje { get; set; }

    public DateTime? FProgFinViaje { get; set; }

    public DateTime? FDespachado { get; set; }

    public DateTime? FStatusUnidad { get; set; }

    public decimal SueldoOperador { get; set; }

    public decimal Compensaciones { get; set; }

    public decimal CompensacionOperador2 { get; set; }

    public decimal LtsViaje { get; set; }

    public decimal RendimientoViaje { get; set; }

    public decimal RendimientoReal { get; set; }

    public decimal LtsEmpresa { get; set; }

    public decimal RendEsperado { get; set; }

    public decimal? LtsEmpthermo1 { get; set; }

    public decimal? LtsEmpthermo2 { get; set; }

    public decimal? LtsViajethermo1 { get; set; }

    public decimal? LtsViajethermo2 { get; set; }

    public decimal? RendEspthermo1 { get; set; }

    public decimal? RendEspthermo2 { get; set; }

    public decimal? RendRealthermo1 { get; set; }

    public decimal? RendRealthermo2 { get; set; }

    public decimal? TonViaje { get; set; }

    public decimal SueldoOperador2 { get; set; }

    public string? NoKit { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? IdDolly { get; set; }

    public string? IdIngreso { get; set; }

    public string? Thermo1 { get; set; }

    public string? Thermo2 { get; set; }

    public string? IdLinearem1 { get; set; }

    public string? IdLinearem2 { get; set; }

    public string StatusViaje { get; set; } = null!;

    public string? ConfirmaViaje { get; set; }

    public string StatusDesp { get; set; } = null!;

    public string Viajeactual { get; set; } = null!;

    public string? StatusCs { get; set; }

    public int? IdConfirmacion { get; set; }

    public int KmsViaje { get; set; }

    public string Observacionesviaje { get; set; } = null!;

    public string? NoTarjetaLlave { get; set; }

    public string? NumConfirmacion { get; set; }

    public string? CentroCosto { get; set; }

    public decimal? CapacidadCajas { get; set; }

    public int? TipoPago01 { get; set; }

    public string? Batch { get; set; }

    public int? TipoPago02 { get; set; }

    public int? IdTipoviaje { get; set; }

    public string? NumShipment { get; set; }

    public int Liberado { get; set; }

    public int ConfirmacionIave { get; set; }

    public int? IdAreaConc { get; set; }

    public int? IdAreaviaje { get; set; }

    public int? IdAreapago { get; set; }

    public decimal? RendimientoReseteo { get; set; }

    public int? NoTransferencia { get; set; }

    public decimal? ProporcionalFlete { get; set; }

    public string? StatusLiberado { get; set; }

    public decimal? TipoCargado { get; set; }

    public decimal? TipoTractor { get; set; }

    public decimal? LtsReseteo { get; set; }

    public decimal? TipoVacio { get; set; }

    public int IdStatusviaje { get; set; }

    public DateTime FIniStatus { get; set; }

    public string CargadovacioRem1 { get; set; } = null!;

    public string CargadovacioRem2 { get; set; } = null!;

    public int IdContrato { get; set; }

    public int IdTipoServicio { get; set; }

    public decimal? PagarSueldo { get; set; }

    public decimal? RendReseteoThermo1 { get; set; }

    public decimal? RendReseteoThermo2 { get; set; }

    public string TipoSueldo { get; set; } = null!;

    public int IdCliente { get; set; }

    public int IdTipoOperacion { get; set; }

    public int Incentivo { get; set; }

    public decimal MontoIncentivo { get; set; }

    public decimal DescuentoTransbordo { get; set; }

    public string Cupon { get; set; } = null!;

    public string LugarCita { get; set; } = null!;

    public int? IdBasectrocosto { get; set; }

    public string? RemisionVjeI { get; set; }

    public string? RemisionVjeR { get; set; }

    public int? RutaRegreso { get; set; }

    public int? IdAsignacionOrig { get; set; }

    public int? TipoViaje { get; set; }

    public string? UnidadAdicionalI { get; set; }

    public string? UnidadAdicionalR { get; set; }

    public DateTime? FIniCarga { get; set; }

    public DateTime? FFinCarga { get; set; }

    public DateTime? FCita { get; set; }

    public DateTime? FIniDescarga { get; set; }

    public DateTime? FFinDescarga { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public string? PlacaTipoTrator { get; set; }

    public string? PlacaTipoRem1 { get; set; }

    public string? PlacaTipoRem2 { get; set; }

    public int? KmsRealIni { get; set; }

    public DateTime? FechaLiberado { get; set; }

    public string? UsuarioLiberado { get; set; }

    public string? UserModiFrInicio { get; set; }

    public string? UserModiFrFin { get; set; }

    public DateTime? FechaModiFrInicio { get; set; }

    public DateTime? FechaModiFrFin { get; set; }

    public int IdReseteo { get; set; }

    public int? IdAreaPreliq { get; set; }

    public int? NoPreliq { get; set; }

    public int? PorcPago { get; set; }

    public string? IdBitacora { get; set; }

    public int? CodigoEventoSfera { get; set; }

    public int? IdSucursal { get; set; }

    public string? ViajeCargado { get; set; }

    public virtual ICollection<DespAsignacion> DespAsignacions { get; set; } = new List<DespAsignacion>();

    public virtual ICollection<DespBitacorastatusviaje> DespBitacorastatusviajes { get; set; } = new List<DespBitacorastatusviaje>();

    public virtual ICollection<DespOrdenCruce> DespOrdenCruces { get; set; } = new List<DespOrdenCruce>();

    public virtual ICollection<DespRemolquesHistoriastatus> DespRemolquesHistoriastatuses { get; set; } = new List<DespRemolquesHistoriastatus>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoConfiguracionviaje? IdConfiguracionviajeNavigation { get; set; }

    public virtual DespContrato IdContratoNavigation { get; set; } = null!;

    public virtual PersonalPersonal? IdPersonalNavigation { get; set; }

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual TraficoViajeTiposervicio IdTipoServicioNavigation { get; set; } = null!;

    public virtual MttoUnidade? IdUnidadNavigation { get; set; }

    public virtual ICollection<SeguridadEvaluacionop> SeguridadEvaluacionops { get; set; } = new List<SeguridadEvaluacionop>();

    public virtual TraficoCargassugerida? TraficoCargassugerida { get; set; }

    public virtual ICollection<TraficoGuium> TraficoGuia { get; set; } = new List<TraficoGuium>();

    public virtual TraficoLiquidacion? TraficoLiquidacion { get; set; }

    public virtual ICollection<TraficoLiquidacionCaSeta> TraficoLiquidacionCaSeta { get; set; } = new List<TraficoLiquidacionCaSeta>();

    public virtual ICollection<TraficoRenglonViaje> TraficoRenglonViajes { get; set; } = new List<TraficoRenglonViaje>();

    public virtual ICollection<TraficoViajePedido> TraficoViajePedidos { get; set; } = new List<TraficoViajePedido>();

    public virtual ICollection<TraficoViajePunto> TraficoViajePuntos { get; set; } = new List<TraficoViajePunto>();

    public virtual TraficoViajeTransferido? TraficoViajeTransferido { get; set; }

    public virtual SeguridadUsuario? UserModiFrFinNavigation { get; set; }

    public virtual SeguridadUsuario? UserModiFrInicioNavigation { get; set; }
}
