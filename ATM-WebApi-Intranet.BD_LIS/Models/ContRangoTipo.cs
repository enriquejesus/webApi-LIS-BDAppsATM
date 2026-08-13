using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContRangoTipo
{
    public int IdTiporango { get; set; }

    public string? TipoRango { get; set; }

    public virtual ICollection<ContRangoCuentum> ContRangoCuenta { get; set; } = new List<ContRangoCuentum>();
}
