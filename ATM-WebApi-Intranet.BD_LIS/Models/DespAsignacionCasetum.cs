using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAsignacionCasetum
{
    public int IdAsignacion { get; set; }

    public int IdCaseta { get; set; }

    public int Consecutivo { get; set; }

    public virtual DespAsignacion IdAsignacionNavigation { get; set; } = null!;

    public virtual TraficoCasetum IdCasetaNavigation { get; set; } = null!;
}
