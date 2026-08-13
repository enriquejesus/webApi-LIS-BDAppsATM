using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatTipoDocNumAutorizacion
{
    public int IdTipoDoc { get; set; }

    public string Descripcion { get; set; } = null!;
}
