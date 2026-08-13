using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatFraccionArancelarium
{
    public int IdFraccionArancelaria { get; set; }

    public string ClaveFraccionArancelaria { get; set; } = null!;

    public string DescripcionFraccionArancelaria { get; set; } = null!;

    public string EstatusFraccionArancelaria { get; set; } = null!;

    public virtual ICollection<TraficoProducto> TraficoProductos { get; set; } = new List<TraficoProducto>();
}
