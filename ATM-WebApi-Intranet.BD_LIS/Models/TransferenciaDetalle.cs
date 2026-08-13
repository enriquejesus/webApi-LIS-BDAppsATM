using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TransferenciaDetalle
{
    public int IdTransferencia { get; set; }

    public int Consecutivo { get; set; }

    public int TipoDoc { get; set; }

    public int IdDoc { get; set; }

    public string NumDoc { get; set; } = null!;

    public DateTime FechaDoc { get; set; }

    public string DescCliente { get; set; } = null!;

    public decimal Monto { get; set; }

    public int NoRenglon { get; set; }

    public string DescStatus { get; set; } = null!;

    public string? Observaciones { get; set; }

    public int TipoPago { get; set; }

    public int Statusreceppago { get; set; }

    public string Referenciapago { get; set; } = null!;

    public int IdCliente { get; set; }

    public int? IdMovimiento { get; set; }

    public virtual Transferencium IdTransferenciaNavigation { get; set; } = null!;
}
