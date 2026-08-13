using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCasetaPadre
{
    public int IdCaseta { get; set; }

    public string NombreCaseta { get; set; } = null!;

    public virtual TraficoCasetum IdCasetaNavigation { get; set; } = null!;
}
