using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioCvgastosdetalle
{
    public int IdArea { get; set; }

    public int IdFolio { get; set; }

    public int Renglon { get; set; }

    public string? IdUnidad { get; set; }

    public int IdCvconcepto { get; set; }

    public int IdAreadestino { get; set; }

    public int IdDeptodestino { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Iva { get; set; }

    public decimal Retencion { get; set; }

    public decimal Total { get; set; }

    public string? Obs { get; set; }

    public int? IdOperador { get; set; }

    public virtual InventarioCvgasto InventarioCvgasto { get; set; } = null!;
}
