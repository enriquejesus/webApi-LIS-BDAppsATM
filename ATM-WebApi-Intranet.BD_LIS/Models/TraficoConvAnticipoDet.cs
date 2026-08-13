using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConvAnticipoDet
{
    public int IdConvanticipo { get; set; }

    public int Consecutivo { get; set; }

    public int IdConcepto { get; set; }

    public decimal ImporteAnticipo { get; set; }

    public decimal IvaAnticipo { get; set; }

    public decimal Cantidad { get; set; }

    public virtual TraficoConvAnticipo IdConvanticipoNavigation { get; set; } = null!;
}
