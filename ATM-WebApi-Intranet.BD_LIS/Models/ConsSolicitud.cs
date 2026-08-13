using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsSolicitud
{
    public int IdSolicitud { get; set; }

    public string NumSolicitud { get; set; } = null!;

    public int IdClientepaga { get; set; }

    public int IdRemitente { get; set; }

    public int IdDestinatario { get; set; }

    public string RemitenteNombre { get; set; } = null!;

    public string RemitenteDomicilio { get; set; } = null!;

    public string DestinatarioNombre { get; set; } = null!;

    public string DestinatarioDomicilio { get; set; } = null!;

    public int IdPlazaorigen { get; set; }

    public int IdPlazadestino { get; set; }

    public string Instrucciones { get; set; } = null!;

    public int Recoleccion { get; set; }

    public DateTime? FechaRecoleccionProg { get; set; }

    public int Entrega { get; set; }

    public DateTime? FechaEntregaProg { get; set; }

    public DateTime FechaIngreso { get; set; }

    public int IdSucursalorigen { get; set; }

    public int TipoOrigen { get; set; }

    public int IdStatussol { get; set; }

    public int Recolectado { get; set; }

    public int Entregado { get; set; }

    public int Facturado { get; set; }

    public int IdStatusSeg { get; set; }

    public string Posicion { get; set; } = null!;

    public DateTime FechaStatusSeg { get; set; }

    public int Entregasfallidas { get; set; }

    public string IdIngreso { get; set; } = null!;

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdSucursaldestino { get; set; }

    public int IdSucursalposicion { get; set; }

    public string RecogerEn { get; set; } = null!;

    public string EntregarEn { get; set; } = null!;

    public int IdArea { get; set; }

    public int IdTiposervicio { get; set; }

    public string IdRemolqueactual { get; set; } = null!;

    public string IdUnidadactual { get; set; } = null!;

    public DateTime? FechaLlegadasucdestprog { get; set; }

    public string Referenciaentrega { get; set; } = null!;

    public DateTime FechaBodegaorigenProg { get; set; }

    public int Recoleccionesfallidas { get; set; }

    public string ClientepagaNombre { get; set; } = null!;

    public int OrigenSolicitud { get; set; }

    public int IdSeguro { get; set; }

    public decimal Valordeclarado { get; set; }

    public int IdAreaPedido { get; set; }

    public int IdPedido { get; set; }

    public string AutorizaEntrega { get; set; } = null!;

    public int EstatusSac { get; set; }

    public int IdSolicitudSac { get; set; }

    public string Campo1 { get; set; } = null!;

    public string Campo2 { get; set; } = null!;

    public string Campo3 { get; set; } = null!;

    public string Campo4 { get; set; } = null!;

    public string Campo5 { get; set; } = null!;

    public string Campo6 { get; set; } = null!;

    public string Campo7 { get; set; } = null!;

    public string Campo8 { get; set; } = null!;

    public string Campo9 { get; set; } = null!;

    public int IdAgentead { get; set; }

    public int TipoViaje { get; set; }

    public decimal MontoManiobrasCarga { get; set; }

    public decimal MontoManiobrasDescarga { get; set; }

    public int? IdSucOrigenTarifa { get; set; }

    public int? IdSucDestinoTarifa { get; set; }

    public virtual ICollection<ConsEmbarqueforaneodet> ConsEmbarqueforaneodets { get; set; } = new List<ConsEmbarqueforaneodet>();

    public virtual ICollection<ConsEmbarquelocaldet> ConsEmbarquelocaldets { get; set; } = new List<ConsEmbarquelocaldet>();

    public virtual ICollection<ConsFactura> ConsFacturas { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsSeguimientosolicitud> ConsSeguimientosolicituds { get; set; } = new List<ConsSeguimientosolicitud>();

    public virtual ICollection<ConsSolicituddet> ConsSolicituddets { get; set; } = new List<ConsSolicituddet>();

    public virtual ICollection<ConsSolicitudtrayecto> ConsSolicitudtrayectos { get; set; } = new List<ConsSolicitudtrayecto>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual Cliente IdClientepagaNavigation { get; set; } = null!;

    public virtual Cliente IdDestinatarioNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazadestinoNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaorigenNavigation { get; set; } = null!;

    public virtual Cliente IdRemitenteNavigation { get; set; } = null!;

    public virtual MttoUnidade IdRemolqueactualNavigation { get; set; } = null!;

    public virtual ConsSeguro IdSeguroNavigation { get; set; } = null!;

    public virtual ConsStatusseguimiento IdStatusSegNavigation { get; set; } = null!;

    public virtual ConsStatussolicitud IdStatussolNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursaldestinoNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalorigenNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalposicionNavigation { get; set; } = null!;

    public virtual ConsTiposervicio IdTiposervicioNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadactualNavigation { get; set; } = null!;
}
