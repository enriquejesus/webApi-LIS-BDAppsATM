using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAsignacion
{
    public int IdAsignacion { get; set; }

    public int IdArea { get; set; }

    public int IdRuta { get; set; }

    public int IdConfiguracionviaje { get; set; }

    public int IdOperador2 { get; set; }

    public int IdPersonal { get; set; }

    public string IdUnidad { get; set; } = null!;

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public string IdDolly { get; set; } = null!;

    public string? IdLinearem1 { get; set; }

    public string? IdLinearem2 { get; set; }

    public string? IdIngreso { get; set; }

    public int IdAreaViaje { get; set; }

    public int NoViaje { get; set; }

    public DateTime FechaIngreso { get; set; }

    public DateTime FProgIniViaje { get; set; }

    public DateTime FProgFinViaje { get; set; }

    public DateTime? FDespachado { get; set; }

    public int StatusAsignacion { get; set; }

    public int SeguimientoActual { get; set; }

    public string Observaciones { get; set; } = null!;

    public int IdFlota { get; set; }

    public string NumAsignacion { get; set; } = null!;

    public int IdCausaVacio { get; set; }

    public int IdSeguimiento { get; set; }

    public DateTime FDespachoProg { get; set; }

    public string? NoKit { get; set; }

    public int KmsRuta { get; set; }

    public int KmsRuta1 { get; set; }

    public int IdTipoOperacion { get; set; }

    public int TiempoRuta { get; set; }

    public string SistOrigen { get; set; } = null!;

    public int IdRutaregreso { get; set; }

    public int KmsDeusuario { get; set; }

    public int EjesRegreso { get; set; }

    public int KmsFact { get; set; }

    public decimal CapacidadCargam3 { get; set; }

    public decimal CapacidadCargakg { get; set; }

    public int? IdRemitente { get; set; }

    public int? IdDestinatario { get; set; }

    public decimal? PagarSueldo { get; set; }

    public int Multiple { get; set; }

    public int? IdVentanaChrysler { get; set; }

    public int? IdClasificacionmov { get; set; }

    public string DireccionOrigen { get; set; } = null!;

    public string DireccionDestino { get; set; } = null!;

    public string? ProcesadoSap { get; set; }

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

    public int? IdSucursal { get; set; }

    public virtual ICollection<DespAsignacionCasetum> DespAsignacionCaseta { get; set; } = new List<DespAsignacionCasetum>();

    public virtual ICollection<DespAsignacionGeoreferencium> DespAsignacionGeoreferencia { get; set; } = new List<DespAsignacionGeoreferencium>();

    public virtual ICollection<DespAsignaciondet> DespAsignaciondets { get; set; } = new List<DespAsignaciondet>();

    public virtual ICollection<DespTrasladoequipo> DespTrasladoequipos { get; set; } = new List<DespTrasladoequipo>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual DespCausaVacio IdCausaVacioNavigation { get; set; } = null!;

    public virtual TlocalClasificacionmov? IdClasificacionmovNavigation { get; set; }

    public virtual TraficoConfiguracionviaje IdConfiguracionviajeNavigation { get; set; } = null!;

    public virtual DespFlota IdFlotaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario? IdIngresoNavigation { get; set; }

    public virtual PersonalPersonal IdOperador2Navigation { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual TraficoRutum IdRutaregresoNavigation { get; set; } = null!;

    public virtual DespSeguimiento IdSeguimientoNavigation { get; set; } = null!;

    public virtual DespTipooperacion IdTipoOperacionNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;

    public virtual ICollection<TraficoAnticipo> TraficoAnticipos { get; set; } = new List<TraficoAnticipo>();

    public virtual ICollection<TraficoCombustible> TraficoCombustibles { get; set; } = new List<TraficoCombustible>();

    public virtual TraficoViaje TraficoViaje { get; set; } = null!;
}
