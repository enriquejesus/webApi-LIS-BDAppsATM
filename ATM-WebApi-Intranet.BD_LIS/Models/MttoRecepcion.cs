using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoRecepcion
{
    public int IdRecepcion { get; set; }

    public string IdUnidad { get; set; } = null!;

    public string? Tipo { get; set; }

    public DateTime Fecha { get; set; }

    public int? IdArea { get; set; }

    public int? IdRazon { get; set; }

    public int? IdOperador { get; set; }

    public int? IdAutorizo { get; set; }

    public string? Observaciones { get; set; }

    public int? IdConfirmacion { get; set; }

    public string? MarcasCondicionesEntrega { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdMultiEmpresaUnidad { get; set; }

    public virtual GeneralArea? IdAreaNavigation { get; set; }

    public virtual PersonalPersonal? IdAutorizoNavigation { get; set; }

    public virtual PersonalPersonal? IdOperadorNavigation { get; set; }

    public virtual MttoRazonReparacion? IdRazonNavigation { get; set; }

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;

    public virtual ICollection<MttoEntrega> MttoEntregas { get; set; } = new List<MttoEntrega>();

    public virtual ICollection<MttoNotasOcupacion> MttoNotasOcupacions { get; set; } = new List<MttoNotasOcupacion>();

    public virtual ICollection<MttoOrden> MttoOrdens { get; set; } = new List<MttoOrden>();

    public virtual ICollection<MttoRecepcionDocumento> MttoRecepcionDocumentos { get; set; } = new List<MttoRecepcionDocumento>();

    public virtual ICollection<MttoRepoper> MttoRepopers { get; set; } = new List<MttoRepoper>();
}
