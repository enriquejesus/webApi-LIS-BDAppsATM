using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonRutum
{
    public int IdRuta { get; set; }

    public int IdTramo { get; set; }

    public int DireccionTramo { get; set; }

    public int ConsecutivoRuta { get; set; }

    public string DescTramo { get; set; } = null!;

    public int KmsTramo { get; set; }

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual TraficoTramo IdTramoNavigation { get; set; } = null!;
}
