using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalTiposeg
{
    public int IdTipoSeg { get; set; }

    public string Nombre { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public virtual ICollection<TlocalTipomov> TlocalTipomovs { get; set; } = new List<TlocalTipomov>();

    public virtual ICollection<TlocalTiposegdet> TlocalTiposegdets { get; set; } = new List<TlocalTiposegdet>();
}
