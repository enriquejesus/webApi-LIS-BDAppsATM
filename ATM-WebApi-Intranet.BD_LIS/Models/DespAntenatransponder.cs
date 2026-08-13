using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAntenatransponder
{
    public int IdAntena { get; set; }

    public string NumAntena { get; set; } = null!;

    public int TipoAntena { get; set; }

    public int IdReviso { get; set; }

    public int IdEstacion { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual DespEstacione IdEstacionNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;
}
