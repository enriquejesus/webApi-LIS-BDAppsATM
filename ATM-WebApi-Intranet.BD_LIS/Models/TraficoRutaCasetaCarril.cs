using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRutaCasetaCarril
{
    public int IdRuta { get; set; }

    public int IdCaseta { get; set; }

    public int IdCarril { get; set; }

    public int Orden { get; set; }

    public int Consecutivo { get; set; }

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;
}
