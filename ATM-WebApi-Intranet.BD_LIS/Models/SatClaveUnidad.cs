using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatClaveUnidad
{
    public int IdClaveUnidad { get; set; }

    public string Clave { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<TraficoFactOtro> TraficoFactOtros { get; set; } = new List<TraficoFactOtro>();

    public virtual ICollection<TraficoGuiaAdicionale> TraficoGuiaAdicionales { get; set; } = new List<TraficoGuiaAdicionale>();

    public virtual ICollection<TraficoProducto> TraficoProductos { get; set; } = new List<TraficoProducto>();
}
