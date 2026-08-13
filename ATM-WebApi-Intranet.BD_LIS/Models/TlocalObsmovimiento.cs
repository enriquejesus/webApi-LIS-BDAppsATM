using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalObsmovimiento
{
    public int IdMovimiento { get; set; }

    public int Consecutivo { get; set; }

    public string IdIngreso { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public DateTime FechaSistema { get; set; }

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual TlocalMovimiento IdMovimientoNavigation { get; set; } = null!;
}
