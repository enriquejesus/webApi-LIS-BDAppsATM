using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoParametro
{
    public string ZonaEconomica { get; set; } = null!;

    public decimal Ispt { get; set; }

    public decimal CuotaObrera { get; set; }

    public decimal? FctorInfonavit { get; set; }

    public decimal? TopesueldoImss { get; set; }

    public decimal? FctorexcedImss { get; set; }

    public int IdArea { get; set; }

    public int ConsecutivoEmbargo { get; set; }

    public int? ConsecutivoAdeudo { get; set; }

    public decimal SalarioMinimozona { get; set; }

    public decimal? MontoFijoUtilidades { get; set; }

    public int? ConsecutivoPago { get; set; }

    public string Imss { get; set; } = null!;

    public string RegistroImss { get; set; } = null!;

    public string? ConsecutivoEmbargo1 { get; set; }

    public string? ConsecutivoExtraordinario { get; set; }

    public string? ConsecutivoPrestamo { get; set; }

    public decimal? Fctorotraspercep { get; set; }

    public int? Conceptootraspercep { get; set; }

    public string? ConsecutivoIncapacidad { get; set; }

    public int? ConsecutivoFiniquito { get; set; }

    public int IdAreapago { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;
}
