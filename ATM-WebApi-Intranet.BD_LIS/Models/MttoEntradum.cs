using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoEntradum
{
    public int IdArea { get; set; }

    public int IdEntrada { get; set; }

    public DateTime FechaEntrada { get; set; }

    public DateTime? FechaSalida { get; set; }

    public int? IdAutorizoEntrada { get; set; }

    public int? IdAutorizoSalida { get; set; }

    public string? IdIngreso { get; set; }

    public string? Nota { get; set; }

    public int? IdRazon { get; set; }

    public string? IdUnidad { get; set; }

    public string? Salio { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual MttoRazonReparacion? IdRazonNavigation { get; set; }

    public virtual MttoUnidade? IdUnidadNavigation { get; set; }

    public virtual ICollection<MttoOrden> MttoOrdens { get; set; } = new List<MttoOrden>();
}
