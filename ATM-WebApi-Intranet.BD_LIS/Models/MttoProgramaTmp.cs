using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoProgramaTmp
{
    public DateTime Fecha { get; set; }

    public string IdUnidad { get; set; } = null!;

    public string IdServicio { get; set; } = null!;

    public int? KmsHrs { get; set; }

    public string? TipoMedida { get; set; }
}
