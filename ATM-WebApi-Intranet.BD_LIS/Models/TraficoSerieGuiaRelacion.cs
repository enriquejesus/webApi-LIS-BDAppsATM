using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSerieGuiaRelacion
{
    public int IdRelacion { get; set; }

    public int IdSerieguiaCp { get; set; }

    public int IdSerieguiaRelCp { get; set; }

    public int IdSerieguiaRelFactura { get; set; }
}
