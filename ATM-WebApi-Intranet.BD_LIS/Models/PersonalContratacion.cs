using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalContratacion
{
    public int IdContratacion { get; set; }

    public int IdPersonal { get; set; }

    public DateTime FechaRegistro { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;
}
