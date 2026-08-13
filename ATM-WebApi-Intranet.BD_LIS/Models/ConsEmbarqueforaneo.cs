using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsEmbarqueforaneo
{
    public int IdEmbforaneo { get; set; }

    public int IdAreaOrigenforaneo { get; set; }

    public int IdAreaDestinoforaneo { get; set; }

    public string NumRelacion { get; set; } = null!;

    public int IdStatusembforaneo { get; set; }

    public DateTime FechaIngreso { get; set; }

    public string IdIngreso { get; set; } = null!;

    public int IdAreaPedido { get; set; }

    public int IdPedido { get; set; }

    public int IdArea { get; set; }

    public string IdRemolque { get; set; } = null!;

    public int IdOperador { get; set; }

    public string IdModifico { get; set; } = null!;

    public int Orden { get; set; }

    public string Ciclo { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public DateTime? FechaSalidaprog { get; set; }

    public string IdUnidad { get; set; } = null!;

    public DateTime? FechaSalidareal { get; set; }

    public DateTime? FechaLlegadaprog { get; set; }

    public int IdCorrida { get; set; }

    public DateTime? FechaLlegadareal { get; set; }

    public DateTime? FechaFinembarqueprog { get; set; }

    public DateTime? FechaFinembarquereal { get; set; }

    public DateTime? FechaLlegadadestinoprog { get; set; }

    public DateTime? FechaLlegadadestinoreal { get; set; }

    public int IdAsignacion { get; set; }

    public string IdRemolque1 { get; set; } = null!;

    public string? IdRemolque2 { get; set; }

    public string? IdDolly { get; set; }

    public string? IdLinearem1 { get; set; }

    public int IdRecorrido { get; set; }

    public string SellosRemolque { get; set; } = null!;

    public int IdConfiguracionAutotransporte { get; set; }

    public int IdProductoServicio { get; set; }

    public int IdClaveUnidad { get; set; }

    public string Descripcion { get; set; } = null!;

    public bool? EsLogisticaInversa { get; set; }

    public decimal? PesoBrutoVehicular { get; set; }

    public bool? EsRegistroIstmo { get; set; }

    public int? IdPoloOrigen { get; set; }

    public int? IdPoloDestino { get; set; }

    public string? IdCcp { get; set; }

    public int? IdEmblocal { get; set; }

    public int? Confirmaciondocs { get; set; }

    public virtual ICollection<ConsEmbarqueforaneodet> ConsEmbarqueforaneodets { get; set; } = new List<ConsEmbarqueforaneodet>();

    public virtual GeneralArea IdAreaDestinoforaneoNavigation { get; set; } = null!;

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual GeneralArea IdAreaOrigenforaneoNavigation { get; set; } = null!;

    public virtual ConsCorridum IdCorridaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdOperadorNavigation { get; set; } = null!;

    public virtual ConsRecorrido IdRecorridoNavigation { get; set; } = null!;

    public virtual MttoUnidade IdRemolqueNavigation { get; set; } = null!;

    public virtual ConsStatusembarqueforaneo IdStatusembforaneoNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;
}
