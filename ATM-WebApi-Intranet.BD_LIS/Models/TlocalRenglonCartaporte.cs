using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalRenglonCartaporte
{
    public int Consecutivo { get; set; }

    public int IdCartaporte { get; set; }

    public int IdArea { get; set; }

    public decimal Cantidad { get; set; }

    public int? Embalaje { get; set; }

    public string? DescripcionProducto { get; set; }

    public decimal Peso { get; set; }

    public decimal VolumenM3 { get; set; }

    public decimal PesoEstimado { get; set; }

    public decimal Importe { get; set; }

    public decimal ImporteReparto { get; set; }

    public int? IdProducto { get; set; }

    public int? IdFraccion { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TlocalCartaporte IdCartaporteNavigation { get; set; } = null!;

    public virtual TraficoProducto? TraficoProducto { get; set; }
}
