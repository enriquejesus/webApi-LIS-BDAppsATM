using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoMovimientoDetalle
{
    public int IdMovimiento { get; set; }

    public int IdConsecutivo { get; set; }

    public int? IdConcepto { get; set; }

    public int? IdCliente { get; set; }

    public string? Referencia { get; set; }

    public decimal? MontoConcepto { get; set; }
}
