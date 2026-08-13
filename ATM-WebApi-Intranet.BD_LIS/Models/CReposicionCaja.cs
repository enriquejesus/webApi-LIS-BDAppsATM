using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CReposicionCaja
{
    public int IdReposicion { get; set; }

    public int? NumReposicion { get; set; }

    public int? IdArea { get; set; }

    public DateTime? FechaReposicion { get; set; }

    public int? TipoReposicion { get; set; }

    public int? IdCaja { get; set; }

    public string? LoteReposicion { get; set; }

    public virtual ICollection<CReposicionDoc> CReposicionDocs { get; set; } = new List<CReposicionDoc>();

    public virtual CCaja? IdCajaNavigation { get; set; }
}
