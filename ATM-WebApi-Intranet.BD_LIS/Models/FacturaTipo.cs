using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FacturaTipo
{
    public int Tipofactura { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<ConsFactura> ConsFacturas { get; set; } = new List<ConsFactura>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();
}
