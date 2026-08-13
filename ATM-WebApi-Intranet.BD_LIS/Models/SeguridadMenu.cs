using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadMenu
{
    public string IdMenu { get; set; } = null!;

    public string? Nombre { get; set; }

    public string IdModulo { get; set; } = null!;

    public string? NetMenupadre { get; set; }

    public int? Framework { get; set; }

    public int? Orden { get; set; }

    public int? IdUnico { get; set; }

    public string? CodigoIso { get; set; }

    public int? MostrarIso { get; set; }

    public string? TituloVentana { get; set; }

    public string? IdMenuPadre { get; set; }

    public virtual SeguridadModulo IdModuloNavigation { get; set; } = null!;

    public virtual ICollection<SeguridadMenuGrupo> SeguridadMenuGrupos { get; set; } = new List<SeguridadMenuGrupo>();

    public virtual ICollection<SeguridadPermisosGrupo> SeguridadPermisosGrupos { get; set; } = new List<SeguridadPermisosGrupo>();
}
