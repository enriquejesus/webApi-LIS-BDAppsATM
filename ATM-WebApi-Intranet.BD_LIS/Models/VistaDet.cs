using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VistaDet
{
    public int IdVistaDet { get; set; }

    public string? IdVista { get; set; }

    public int Consecutivo { get; set; }

    public string Field { get; set; } = null!;

    public string DisplayName { get; set; } = null!;

    public string Width { get; set; } = null!;

    public bool Visible { get; set; }

    public string? CellTemplate { get; set; }

    public int? TipoVista { get; set; }

    public string? Alineacion { get; set; }

    public string? HeaderCellTemplate { get; set; }

    public virtual VistaJ? IdVistaNavigation { get; set; }

    public virtual ICollection<VistaUsuarioDet> VistaUsuarioDets { get; set; } = new List<VistaUsuarioDet>();
}
