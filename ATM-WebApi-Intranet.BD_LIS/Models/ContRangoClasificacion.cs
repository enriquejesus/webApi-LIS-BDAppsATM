using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContRangoClasificacion
{
    public int IdClasificacion { get; set; }

    public string? Clasificacion { get; set; }

    public int Natcuenta { get; set; }

    public virtual ICollection<ContRangoCuentum> ContRangoCuenta { get; set; } = new List<ContRangoCuentum>();
}
