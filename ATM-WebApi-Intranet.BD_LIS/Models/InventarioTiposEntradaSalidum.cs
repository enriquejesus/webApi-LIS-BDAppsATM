using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioTiposEntradaSalidum
{
    public string Tipo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public int Orden { get; set; }
}
