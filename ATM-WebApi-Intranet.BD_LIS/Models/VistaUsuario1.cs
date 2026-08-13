using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VistaUsuario1
{
    public int IdVistaUsuario { get; set; }

    public string? IdVista { get; set; }

    public string Nombre { get; set; } = null!;

    public string? IdUsuario { get; set; }

    public int TipoVista { get; set; }

    public int Activo { get; set; }

    public int? Visible { get; set; }

    public virtual SeguridadUsuario? IdUsuarioNavigation { get; set; }

    public virtual VistaJ? IdVistaNavigation { get; set; }

    public virtual ICollection<VistaUsuarioDet> VistaUsuarioDets { get; set; } = new List<VistaUsuarioDet>();
}
