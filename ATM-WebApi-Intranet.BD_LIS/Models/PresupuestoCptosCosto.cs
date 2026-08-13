using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupuestoCptosCosto
{
    public int IdConcepto { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? CentroCosto { get; set; }

    public string? Contiene { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public int IdClasificacion { get; set; }

    public bool? ActivoFijo { get; set; }

    public bool? Presupuesto { get; set; }

    public virtual ICollection<ComprasInsumo> ComprasInsumos { get; set; } = new List<ComprasInsumo>();
}
