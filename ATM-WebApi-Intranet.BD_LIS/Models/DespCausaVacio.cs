using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespCausaVacio
{
    public int IdCausaVacio { get; set; }

    public string CausaVacio { get; set; } = null!;

    public virtual ICollection<DespAsignacion> DespAsignacions { get; set; } = new List<DespAsignacion>();
}
