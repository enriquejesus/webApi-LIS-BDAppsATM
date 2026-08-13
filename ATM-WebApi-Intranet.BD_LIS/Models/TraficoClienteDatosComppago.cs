using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoClienteDatosComppago
{
    public int IdTrafcteComppago { get; set; }

    public int IdCliente { get; set; }

    public int IdMetodoPago { get; set; }

    public string? CuentaOrigenSat { get; set; }

    public byte? IndTipoBancoSat { get; set; }

    public int? IdBancosat { get; set; }

    public string? BancoExtranjeroSat { get; set; }

    public bool IndDefault { get; set; }

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual FiscalClienteMetodoPago IdMetodoPagoNavigation { get; set; } = null!;
}
