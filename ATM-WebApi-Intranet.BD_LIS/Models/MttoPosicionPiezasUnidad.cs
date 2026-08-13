using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoPosicionPiezasUnidad
{
    public int IdPosPieza { get; set; }

    public string Descripcion { get; set; } = null!;

    public string StatusPos { get; set; } = null!;

    public int? ClasificacionTodos { get; set; }

    public virtual ICollection<MttoDetalleOrden> MttoDetalleOrdens { get; set; } = new List<MttoDetalleOrden>();

    public virtual ICollection<MttoPosicionPiezasUnidadDet> MttoPosicionPiezasUnidadDets { get; set; } = new List<MttoPosicionPiezasUnidadDet>();
}
