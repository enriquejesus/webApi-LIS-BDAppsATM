using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VistaQuery
{
    public int IdVista { get; set; }

    public int Consecutivo { get; set; }

    public string? Dselect { get; set; }

    public string Dfrom { get; set; } = null!;

    public string? Dwhere { get; set; }

    public string Dorderby { get; set; } = null!;

    public virtual Vistum IdVistaNavigation { get; set; } = null!;
}
