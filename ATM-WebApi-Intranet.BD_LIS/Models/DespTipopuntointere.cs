using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTipopuntointere
{
    public int IdTipopuntointeres { get; set; }

    public string Nombre { get; set; } = null!;

    public string Imagen { get; set; } = null!;

    public int Clasificacion { get; set; }

    public virtual ICollection<DespPuntointere> DespPuntointeres { get; set; } = new List<DespPuntointere>();
}
