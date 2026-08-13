using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Producto
{
    public int IdProducto { get; set; }

    public string NumProducto { get; set; } = null!;

    public string DescProducto { get; set; } = null!;

    public int Embalaje { get; set; }

    public int IdFraccion { get; set; }

    public virtual ICollection<ConsFacturadet> ConsFacturadets { get; set; } = new List<ConsFacturadet>();

    public virtual ConsProducto? ConsProducto { get; set; }

    public virtual ICollection<ConsSolicituddet> ConsSolicituddets { get; set; } = new List<ConsSolicituddet>();

    public virtual TipoEmbalaje EmbalajeNavigation { get; set; } = null!;
}
