using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatProductoServicio
{
    public int IdProductoServicio { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public bool Activo { get; set; }

    public bool? DesglosaIva { get; set; }

    public bool? DesglosaRet { get; set; }

    public string ClasifMatPeligroso { get; set; } = null!;

    public string? DescripcionCliente { get; set; }

    public virtual ICollection<TraficoFactOtro> TraficoFactOtros { get; set; } = new List<TraficoFactOtro>();

    public virtual ICollection<TraficoGuiaAdicionale> TraficoGuiaAdicionales { get; set; } = new List<TraficoGuiaAdicionale>();

    public virtual ICollection<TraficoProducto> TraficoProductos { get; set; } = new List<TraficoProducto>();
}
