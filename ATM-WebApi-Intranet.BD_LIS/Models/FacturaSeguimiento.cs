using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FacturaSeguimiento
{
    public int IdSegfactura { get; set; }

    public int IdStatusSeg { get; set; }

    public int IdFactura { get; set; }

    public DateTime FechaStatusSeg { get; set; }

    public string Posicion { get; set; } = null!;

    public string IdUsuario { get; set; } = null!;

    public virtual Factura IdFacturaNavigation { get; set; } = null!;

    public virtual FacturaStatusseguimiento IdStatusSegNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
