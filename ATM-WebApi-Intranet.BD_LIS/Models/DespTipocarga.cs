using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTipocarga
{
    public int IdTipocarga { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<DespRegistroEntsal> DespRegistroEntsals { get; set; } = new List<DespRegistroEntsal>();
}
