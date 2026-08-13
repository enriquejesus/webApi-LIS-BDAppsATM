using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRutum
{
    public int IdRuta { get; set; }

    public int IdTipoRuta { get; set; }

    public string DescRuta { get; set; } = null!;

    public int OrigenRuta { get; set; }

    public int KmsRuta { get; set; }

    public int DestinoRuta { get; set; }

    public decimal TiempoRuta { get; set; }

    public decimal IncentivoRuta { get; set; }

    public decimal? TiempoCd { get; set; }

    public decimal? CompKms { get; set; }

    public decimal? CompTiempo { get; set; }

    public string? Activa { get; set; }

    public int? IdTipoOperacion { get; set; }

    public decimal TiempoUrgente { get; set; }

    public int KmsSct { get; set; }

    public int IdPerfil { get; set; }

    public int MinutosRuta { get; set; }

    public int IdConvanticipo { get; set; }

    public int KmsManual { get; set; }

    public int IdClasificacion { get; set; }

    public decimal? IpkEsperado { get; set; }

    public decimal KmsVuelta { get; set; }

    public int? KmsOperadorSueldo { get; set; }

    public string? HorasRuta { get; set; }

    public int? EvitarFerri { get; set; }

    public int? EvitarPuente { get; set; }

    public int? EvitarAutopista { get; set; }

    public decimal? MaxAnticipo { get; set; }

    public decimal? MaxValeLtsCombustible { get; set; }

    public decimal LitrosAutorizados { get; set; }

    public int? KmsContrato { get; set; }

    public bool Circuito { get; set; }

    public int CirculoServicio { get; set; }

    public int RegistroIstmo { get; set; }

    public int? IdPoloOrigen { get; set; }

    public int? IdPoloDestino { get; set; }

    public decimal PorcentajeSueldo { get; set; }

    public virtual ICollection<DespAsignacion> DespAsignacionIdRutaNavigations { get; set; } = new List<DespAsignacion>();

    public virtual ICollection<DespAsignacion> DespAsignacionIdRutaregresoNavigations { get; set; } = new List<DespAsignacion>();

    public virtual ICollection<DespConvenioAnticipoRutum> DespConvenioAnticipoRuta { get; set; } = new List<DespConvenioAnticipoRutum>();

    public virtual ICollection<DespPedidoRenglon> DespPedidoRenglons { get; set; } = new List<DespPedidoRenglon>();

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespRamal> DespRamals { get; set; } = new List<DespRamal>();

    public virtual ICollection<DespRelrutaremdest> DespRelrutaremdests { get; set; } = new List<DespRelrutaremdest>();

    public virtual ICollection<DespRutaOptima> DespRutaOptimas { get; set; } = new List<DespRutaOptima>();

    public virtual ICollection<DespSeguimientoAsignacion> DespSeguimientoAsignacions { get; set; } = new List<DespSeguimientoAsignacion>();

    public virtual TraficoPlaza DestinoRutaNavigation { get; set; } = null!;

    public virtual TraficoRutaClasificacion IdClasificacionNavigation { get; set; } = null!;

    public virtual TraficoRutaPerfil IdPerfilNavigation { get; set; } = null!;

    public virtual TraficoTipoRutum IdTipoRutaNavigation { get; set; } = null!;

    public virtual TraficoPlaza OrigenRutaNavigation { get; set; } = null!;

    public virtual ICollection<RoutechPedido> RoutechPedidos { get; set; } = new List<RoutechPedido>();

    public virtual ICollection<TraficoCargassugerida> TraficoCargassugerida { get; set; } = new List<TraficoCargassugerida>();

    public virtual ICollection<TraficoCasetaxml> TraficoCasetaxmls { get; set; } = new List<TraficoCasetaxml>();

    public virtual ICollection<TraficoComisionRutaProducto> TraficoComisionRutaProductos { get; set; } = new List<TraficoComisionRutaProducto>();

    public virtual ICollection<TraficoConveniosRelacion> TraficoConveniosRelacions { get; set; } = new List<TraficoConveniosRelacion>();

    public virtual ICollection<TraficoGasoRutum> TraficoGasoRuta { get; set; } = new List<TraficoGasoRutum>();

    public virtual ICollection<TraficoGuiaOtroPermisionario> TraficoGuiaOtroPermisionarios { get; set; } = new List<TraficoGuiaOtroPermisionario>();

    public virtual ICollection<TraficoRendTon> TraficoRendTons { get; set; } = new List<TraficoRendTon>();

    public virtual ICollection<TraficoRenglonRutum> TraficoRenglonRuta { get; set; } = new List<TraficoRenglonRutum>();

    public virtual ICollection<TraficoRetroactivo> TraficoRetroactivos { get; set; } = new List<TraficoRetroactivo>();

    public virtual ICollection<TraficoRutaCasetum> TraficoRutaCaseta { get; set; } = new List<TraficoRutaCasetum>();

    public virtual TraficoRutaDatosxml? TraficoRutaDatosxml { get; set; }

    public virtual ICollection<TraficoRutaGeoreferencium> TraficoRutaGeoreferencia { get; set; } = new List<TraficoRutaGeoreferencium>();

    public virtual ICollection<TraficoRutaGeoreferenciaxml> TraficoRutaGeoreferenciaxmls { get; set; } = new List<TraficoRutaGeoreferenciaxml>();

    public virtual ICollection<TraficoRutaParadaxml> TraficoRutaParadaxmls { get; set; } = new List<TraficoRutaParadaxml>();

    public virtual ICollection<TraficoRutaVale> TraficoRutaVales { get; set; } = new List<TraficoRutaVale>();

    public virtual ICollection<TraficoSalarioUnidrutum> TraficoSalarioUnidruta { get; set; } = new List<TraficoSalarioUnidrutum>();

    public virtual ICollection<TraficoTramoxml> TraficoTramoxmls { get; set; } = new List<TraficoTramoxml>();

    public virtual ICollection<TraficoViaje> TraficoViajes { get; set; } = new List<TraficoViaje>();
}
