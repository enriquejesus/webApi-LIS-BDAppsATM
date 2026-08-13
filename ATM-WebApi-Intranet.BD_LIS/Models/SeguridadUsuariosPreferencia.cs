using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadUsuariosPreferencia
{
    public int IdPreferencia { get; set; }

    public string IdUsuario { get; set; } = null!;

    public string Modulo { get; set; } = null!;

    public int? Menu { get; set; }

    public int? Tema { get; set; }

    public string? Imagen { get; set; }

    public int? Indicadores { get; set; }

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
