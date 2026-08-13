using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AccidentesPolizafoto
{
    public string IdUnidad { get; set; } = null!;

    public string IdPoliza { get; set; } = null!;

    public int IdFoto { get; set; }

    public byte[]? Fotoemp { get; set; }
}
