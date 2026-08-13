using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmRendimiento
{
    public string IdModelo { get; set; } = null!;

    public decimal Sv { get; set; }

    public decimal? Sc { get; set; }

    public decimal Fv { get; set; }

    public decimal? Fc { get; set; }
}
