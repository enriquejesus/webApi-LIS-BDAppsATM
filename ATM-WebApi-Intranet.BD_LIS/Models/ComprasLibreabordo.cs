using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasLibreabordo
{
    public int IdLibreabordo { get; set; }

    public string? Descripcion { get; set; }

    public string? Estatus { get; set; }
}
