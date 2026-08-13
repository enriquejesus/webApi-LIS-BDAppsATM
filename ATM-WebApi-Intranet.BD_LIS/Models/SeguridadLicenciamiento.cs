using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadLicenciamiento
{
    public int IdLicenciamiento { get; set; }

    public string IdUsuario { get; set; } = null!;

    public DateTime FechaInicio { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public DateTime? FechaFin { get; set; }

    public string? Token { get; set; }

    public string? DireccionIp { get; set; }

    public string? Modulo { get; set; }

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
