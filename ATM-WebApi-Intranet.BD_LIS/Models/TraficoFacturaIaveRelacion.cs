using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoFacturaIaveRelacion
{
    public int IdUnico { get; set; }

    public int? IdRelacion { get; set; }

    public int IdFactura { get; set; }

    public string Archivo { get; set; } = null!;

    public int IdIva { get; set; }

    public int IdSegmentacion { get; set; }

    public virtual TraficoFacturaIave IdFacturaNavigation { get; set; } = null!;

    public virtual GeneralIva IdIvaNavigation { get; set; } = null!;
}
