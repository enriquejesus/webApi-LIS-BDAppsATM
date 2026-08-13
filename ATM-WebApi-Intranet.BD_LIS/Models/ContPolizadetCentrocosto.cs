using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPolizadetCentrocosto
{
    public int IdPolizadetCentrocosto { get; set; }

    public int IdPoliza { get; set; }

    public int IdConsecutivo { get; set; }

    public string Centrocosto { get; set; } = null!;

    public int IdCentrocosto { get; set; }

    public int ConsecutivoCc { get; set; }

    public virtual ContPolizadet ContPolizadet { get; set; } = null!;
}
