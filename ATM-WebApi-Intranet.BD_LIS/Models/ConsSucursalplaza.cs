using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsSucursalplaza
{
    public int IdConsecutivo { get; set; }

    public int IdArea { get; set; }

    public int IdPlaza { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;
}
