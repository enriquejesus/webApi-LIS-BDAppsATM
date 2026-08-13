using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VComprasOrdenGroupByMesProveedor
{
    public string? Nombre { get; set; }

    public int IdProveedor { get; set; }

    public int? Fecha { get; set; }

    public int? NumOrdenes { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int? Pendiente { get; set; }
}
