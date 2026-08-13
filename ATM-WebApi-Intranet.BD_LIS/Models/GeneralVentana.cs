using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralVentana
{
    public int IdVentana { get; set; }

    public string? Nombre { get; set; }

    public string? IdModulo { get; set; }

    public string Subpantalla { get; set; } = null!;

    public virtual ICollection<GeneralVideo> GeneralVideos { get; set; } = new List<GeneralVideo>();

    public virtual SeguridadModulo? IdModuloNavigation { get; set; }
}
