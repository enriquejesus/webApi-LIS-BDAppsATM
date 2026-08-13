using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsZonalocalplaza
{
    public int IdConsecutivo { get; set; }

    public int IdZonalocal { get; set; }

    public int IdPlaza { get; set; }

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;

    public virtual ConsZonalocal IdZonalocalNavigation { get; set; } = null!;
}
