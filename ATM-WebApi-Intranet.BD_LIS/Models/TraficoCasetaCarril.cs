using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCasetaCarril
{
    public int IdCaseta { get; set; }

    public int IdCarril { get; set; }

    public string NombreCarril { get; set; } = null!;

    public virtual TraficoCasetum IdCasetaNavigation { get; set; } = null!;
}
