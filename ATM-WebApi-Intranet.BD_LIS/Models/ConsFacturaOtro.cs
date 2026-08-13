using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsFacturaOtro
{
    public int IdFactotro { get; set; }

    public int IdFacturacons { get; set; }

    public int IdOtro { get; set; }

    public decimal MontoOtro { get; set; }

    public decimal MontoIvaOtro { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public decimal MontoRetencion { get; set; }

    public virtual ConsFactura IdFacturaconsNavigation { get; set; } = null!;

    public virtual TraficoFactOtro IdOtroNavigation { get; set; } = null!;
}
