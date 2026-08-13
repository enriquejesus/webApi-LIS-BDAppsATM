using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalGastodet
{
    public int IdGasto { get; set; }

    public int Consecutivo { get; set; }

    public int? IdConcepto { get; set; }

    public string DescConcepto { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal MontoConcepto { get; set; }

    public decimal IvaConcepto { get; set; }

    public int IdMovimiento { get; set; }

    public string Referencia { get; set; } = null!;

    public string Observaciones { get; set; } = null!;

    public virtual TlocalGasto IdGastoNavigation { get; set; } = null!;
}
