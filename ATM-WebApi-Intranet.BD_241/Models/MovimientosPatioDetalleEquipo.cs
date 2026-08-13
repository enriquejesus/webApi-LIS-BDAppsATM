using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class MovimientosPatioDetalleEquipo
{
    public int IdDetalleEquipo { get; set; }

    public int IdMovimiento { get; set; }

    public string IdUnidad { get; set; } = null!;

    public string RolEquipo { get; set; } = null!;

    public virtual MovimientosPatio IdMovimientoNavigation { get; set; } = null!;
}
