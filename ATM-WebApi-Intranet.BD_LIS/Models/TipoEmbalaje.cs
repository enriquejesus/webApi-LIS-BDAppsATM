using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TipoEmbalaje
{
    public int Embalaje { get; set; }

    public string DescEmbalaje { get; set; } = null!;

    public virtual ICollection<ConsFacturadet> ConsFacturadets { get; set; } = new List<ConsFacturadet>();

    public virtual ICollection<ConsSolicituddet> ConsSolicituddets { get; set; } = new List<ConsSolicituddet>();

    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
