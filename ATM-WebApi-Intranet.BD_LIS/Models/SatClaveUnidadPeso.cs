using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatClaveUnidadPeso
{
    public int IdClaveUnidadPeso { get; set; }

    public string ClaveUnidadPeso { get; set; } = null!;

    public string NombreClave { get; set; } = null!;

    public string DescripcionClave { get; set; } = null!;

    public string BanderaClave { get; set; } = null!;

    public string EstatusClaveUnidad { get; set; } = null!;

    public virtual ICollection<TraficoProducto> TraficoProductos { get; set; } = new List<TraficoProducto>();
}
