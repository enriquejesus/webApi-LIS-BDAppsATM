using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupTabla
{
    public int IdTabla { get; set; }

    public string? Descripcion { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<PresupTablaDet> PresupTablaDets { get; set; } = new List<PresupTablaDet>();
}
