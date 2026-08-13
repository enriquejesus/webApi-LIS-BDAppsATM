using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatTipoEmbalaje
{
    public int IdTipoEmbalaje { get; set; }

    public string ClaveTipoEmbalaje { get; set; } = null!;

    public string DescripcionTipoEmbalaje { get; set; } = null!;

    public string EstatusTipoEmbalaje { get; set; } = null!;

    public virtual ICollection<TraficoProducto> TraficoProductos { get; set; } = new List<TraficoProducto>();
}
