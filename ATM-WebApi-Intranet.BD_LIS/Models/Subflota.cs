using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Subflota
{
    public int IdSubflota { get; set; }

    public string? Descripcion { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public virtual SeguridadUsuario? IdIngresoNavigation { get; set; }

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();
}
