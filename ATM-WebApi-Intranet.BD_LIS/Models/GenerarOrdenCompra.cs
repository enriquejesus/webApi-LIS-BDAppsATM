using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GenerarOrdenCompra
{
    public int IdTipoOrden { get; set; }

    public string Descripcion { get; set; } = null!;
}
