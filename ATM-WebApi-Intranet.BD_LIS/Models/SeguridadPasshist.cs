using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadPasshist
{
    public string IdUsuario { get; set; } = null!;

    public int Consecutivo { get; set; }

    public string IdPassword { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
