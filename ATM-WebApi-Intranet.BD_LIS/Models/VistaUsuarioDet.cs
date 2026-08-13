using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VistaUsuarioDet
{
    public int IdVistaUsuarioDet { get; set; }

    public int? IdVistaUsuario { get; set; }

    public int? IdVistaDet { get; set; }

    public string Encabezado { get; set; } = null!;

    public string Ancho { get; set; } = null!;

    public int Orden { get; set; }

    public int? TipoVista { get; set; }

    public string? Alineacion { get; set; }

    public int Visible { get; set; }

    public string Celltemplate { get; set; } = null!;

    public virtual VistaDet? IdVistaDetNavigation { get; set; }

    public virtual VistaUsuario1? IdVistaUsuarioNavigation { get; set; }
}
