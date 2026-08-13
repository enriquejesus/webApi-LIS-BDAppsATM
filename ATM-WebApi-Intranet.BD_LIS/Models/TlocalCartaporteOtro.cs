using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalCartaporteOtro
{
    public int IdArea { get; set; }

    public decimal Monto { get; set; }

    public int Consecutivo { get; set; }

    public decimal MontoIvaOtro { get; set; }

    public string DescOtro { get; set; } = null!;

    public decimal MontoNcargo { get; set; }

    public decimal MontoNcredito { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? MontoUnitario { get; set; }

    public int? IdOtro { get; set; }

    public int IdCartaporte { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TlocalCartaporte IdCartaporteNavigation { get; set; } = null!;

    public virtual TraficoFactOtro? IdOtroNavigation { get; set; }
}
