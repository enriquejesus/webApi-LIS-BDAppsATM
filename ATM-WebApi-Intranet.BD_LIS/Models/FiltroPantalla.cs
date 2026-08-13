using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FiltroPantalla
{
    public int IdFiltro { get; set; }

    public int IdVentana { get; set; }

    public string IdUsuario { get; set; } = null!;

    public int FiltroActivo { get; set; }

    public virtual ICollection<FiltroPantalladet> FiltroPantalladets { get; set; } = new List<FiltroPantalladet>();

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;

    public virtual Ventana IdVentanaNavigation { get; set; } = null!;
}
