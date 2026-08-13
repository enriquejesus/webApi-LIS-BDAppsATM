using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoSolicitudPagoConcepto
{
    public int IdConcepto { get; set; }

    public string NumConcepto { get; set; } = null!;

    public string DescConcepto { get; set; } = null!;

    public int IdConceptoBanco { get; set; }

    public string Status { get; set; } = null!;

    public int NaturalezaConcepto { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModificacion { get; set; }

    public int TipoAdeudo { get; set; }

    public int? IdConceptoSat { get; set; }

    public string? DescConceptoAgrupa { get; set; }

    public string? AliasLayout { get; set; }

    public virtual ICollection<RhoSolicitudPagoDet> RhoSolicitudPagoDets { get; set; } = new List<RhoSolicitudPagoDet>();
}
