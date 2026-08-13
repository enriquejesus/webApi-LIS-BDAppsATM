using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTiposeg
{
    public int IdTipoSeg { get; set; }

    public string Nombre { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public virtual ICollection<DespSeguimiento> DespSeguimientos { get; set; } = new List<DespSeguimiento>();

    public virtual ICollection<DespTiposegdet> DespTiposegdets { get; set; } = new List<DespTiposegdet>();
}
