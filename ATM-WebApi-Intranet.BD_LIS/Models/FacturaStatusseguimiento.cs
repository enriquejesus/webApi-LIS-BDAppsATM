using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FacturaStatusseguimiento
{
    public int IdStatusSeg { get; set; }

    public string StatusSeguimiento { get; set; } = null!;

    public string DescStatusseg { get; set; } = null!;

    public string PosicionDefault { get; set; } = null!;

    public virtual ICollection<ConsFactura> ConsFacturas { get; set; } = new List<ConsFactura>();

    public virtual ICollection<FacturaSeguimiento> FacturaSeguimientos { get; set; } = new List<FacturaSeguimiento>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
