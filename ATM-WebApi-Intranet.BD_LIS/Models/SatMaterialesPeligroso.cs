using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatMaterialesPeligroso
{
    public int IdMaterialPeligroso { get; set; }

    public string ClaveMaterialPeligroso { get; set; } = null!;

    public string DescripcionMaterialPeligroso { get; set; } = null!;

    public string ClaseMaterialPeligroso { get; set; } = null!;

    public string EstatusMaterialPeligroso { get; set; } = null!;

    public virtual ICollection<TraficoProducto> TraficoProductos { get; set; } = new List<TraficoProducto>();
}
