using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoComisionRutaProducto
{
    public int IdComision { get; set; }

    public int IdProducto { get; set; }

    public int IdFraccion { get; set; }

    public int IdRuta { get; set; }

    public string Combinacion { get; set; } = null!;

    public decimal MontoFlete { get; set; }

    public decimal RendimientoMin { get; set; }

    public decimal PorcComision { get; set; }

    public decimal MontoPago { get; set; }

    public decimal RendimientoMax { get; set; }

    public string TodasRutas { get; set; } = null!;

    public string TodosProductos { get; set; } = null!;

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual TraficoProducto TraficoProducto { get; set; } = null!;
}
