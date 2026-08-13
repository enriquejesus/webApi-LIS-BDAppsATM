using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FacturaStatus
{
    public int IdStatusFactura { get; set; }

    public string StatusFactura { get; set; } = null!;

    public string DescStatusFactura { get; set; } = null!;

    public virtual ICollection<ConsFactura> ConsFacturas { get; set; } = new List<ConsFactura>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
