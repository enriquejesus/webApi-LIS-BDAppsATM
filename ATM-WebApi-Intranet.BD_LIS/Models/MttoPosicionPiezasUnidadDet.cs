using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoPosicionPiezasUnidadDet
{
    public int IdUnico { get; set; }

    public int IdPosPieza { get; set; }

    public int IdClasificacion { get; set; }

    public virtual MttoPosicionPiezasUnidad IdPosPiezaNavigation { get; set; } = null!;
}
