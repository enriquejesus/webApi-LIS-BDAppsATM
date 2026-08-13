using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoMovimientoPaso
{
    public string NumFactura { get; set; } = null!;

    public int IdMovimiento { get; set; }

    public decimal Monto { get; set; }

    public DateTime? FechaPago { get; set; }

    public DateTime? FechaCancelación { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int? IdDeposito { get; set; }

    public int Estatus { get; set; }

    public int Accion { get; set; }
}
