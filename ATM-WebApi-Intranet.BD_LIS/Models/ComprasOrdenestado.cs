using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasOrdenestado
{
    public int IdAreaOrden { get; set; }

    public int IdOrdenCompra { get; set; }

    public int Estado { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime Fechaestado { get; set; }

    public int? IdMotivodevo { get; set; }

    public string? Obsmotivodevo { get; set; }

    public virtual ComprasOrden ComprasOrden { get; set; } = null!;
}
