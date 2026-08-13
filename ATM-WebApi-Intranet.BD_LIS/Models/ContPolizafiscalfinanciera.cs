using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPolizafiscalfinanciera
{
    public int IdPolizafiscalfinanciera { get; set; }

    public int? IdPolizafiscal { get; set; }

    public int? IdPolizafinanciera { get; set; }

    public string IdentificadorPolizafiscal { get; set; } = null!;

    public string IdentificadorPolizafinanciera { get; set; } = null!;

    public virtual ContPoliza? IdPolizafinancieraNavigation { get; set; }

    public virtual ContPoliza? IdPolizafiscalNavigation { get; set; }
}
