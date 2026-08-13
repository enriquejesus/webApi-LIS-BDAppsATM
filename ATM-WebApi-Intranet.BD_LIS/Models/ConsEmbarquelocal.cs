using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsEmbarquelocal
{
    public int IdEmblocal { get; set; }

    public string NumReparto { get; set; } = null!;

    public int IdArea { get; set; }

    public int IdOperador { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public int IdStatusemblocal { get; set; }

    public string IdIngreso { get; set; } = null!;

    public int KmsInicio { get; set; }

    public DateTime FechaIngreso { get; set; }

    public string IdUnidad { get; set; } = null!;

    public int KmsFin { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public string? IdRemolque { get; set; }

    public string? IdRemolque2 { get; set; }

    public int EsComplementoCp { get; set; }

    public int IdRuta { get; set; }

    public int IdConfiguracionAutotransporte { get; set; }

    public string TipoComprobante { get; set; } = null!;

    public int IdProductoServicio { get; set; }

    public int IdClaveUnidad { get; set; }

    public string Descripcion { get; set; } = null!;

    public bool? EsLogisticaInversa { get; set; }

    public decimal? PesoBrutoVehicular { get; set; }

    public bool? EsRegistroIstmo { get; set; }

    public int? IdPoloOrigen { get; set; }

    public int? IdPoloDestino { get; set; }

    public string? IdCcp { get; set; }

    public virtual ICollection<ConsEmbarquelocaldet> ConsEmbarquelocaldets { get; set; } = new List<ConsEmbarquelocaldet>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdOperadorNavigation { get; set; } = null!;

    public virtual ConsStatusembarquelocal IdStatusemblocalNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;
}
