using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasOrdenautorizo
{
    public int IdAreaOrden { get; set; }

    public int IdOrdenCompra { get; set; }

    public int IdAutorizo { get; set; }

    public int? Autorizado { get; set; }

    public int? Orden { get; set; }

    public virtual ComprasOrden ComprasOrden { get; set; } = null!;
}
