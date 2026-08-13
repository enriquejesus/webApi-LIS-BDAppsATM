using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaPago
{
    public int NoGuia { get; set; }

    public int IdArea { get; set; }

    public int IdMetodoPago { get; set; }

    public string? NoCuenta { get; set; }

    public virtual FiscalClienteMetodoPago IdMetodoPagoNavigation { get; set; } = null!;

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;
}
