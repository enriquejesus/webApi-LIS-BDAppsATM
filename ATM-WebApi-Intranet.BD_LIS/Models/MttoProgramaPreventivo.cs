using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoProgramaPreventivo
{
    public string IdUnidad { get; set; } = null!;

    public string IdServicio { get; set; } = null!;

    public int Secuencia { get; set; }

    public decimal? KmsProg { get; set; }

    public decimal? KmsReal { get; set; }

    public DateTime? FProg { get; set; }

    public DateTime? FReal { get; set; }
}
