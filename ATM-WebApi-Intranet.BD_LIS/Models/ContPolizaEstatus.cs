using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPolizaEstatus
{
    public int IdEstatusPoliza { get; set; }

    public string Descripcion { get; set; } = null!;
}
