using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VExistenciaAlmacenInsumo
{
    public string IdInsumo { get; set; } = null!;

    public string? ExistenciaEnAlmacen { get; set; }
}
