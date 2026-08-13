using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTipoagentead
{
    public int IdTipoag { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<DespAgentead> DespAgenteads { get; set; } = new List<DespAgentead>();
}
