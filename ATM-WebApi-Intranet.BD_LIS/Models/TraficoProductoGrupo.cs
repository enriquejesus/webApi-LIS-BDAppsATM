using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoProductoGrupo
{
    public int IdGrupo { get; set; }

    public string DescGrupo { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual ICollection<TraficoProducto> TraficoProductos { get; set; } = new List<TraficoProducto>();
}
