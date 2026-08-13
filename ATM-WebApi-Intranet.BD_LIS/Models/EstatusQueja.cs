using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class EstatusQueja
{
    public int IdEstatus { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<AccidentesQuejasysugerencia> AccidentesQuejasysugerencia { get; set; } = new List<AccidentesQuejasysugerencia>();
}
