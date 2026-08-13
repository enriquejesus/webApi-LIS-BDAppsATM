using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadMenusPadre
{
    public int Id { get; set; }

    public string? IdMenu { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Imagen { get; set; }

    public int Orden { get; set; }

    public string IdModulo { get; set; } = null!;

    public int? Nivel { get; set; }

    public string? IdMenuPadre { get; set; }

    public virtual SeguridadModulo IdModuloNavigation { get; set; } = null!;
}
