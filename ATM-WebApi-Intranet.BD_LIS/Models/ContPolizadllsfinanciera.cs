using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPolizadllsfinanciera
{
    public int IdPolizadllsfinanciera { get; set; }

    public int? IdPolizadlls { get; set; }

    public int? IdPolizafinanciera { get; set; }

    public string? IdentificadorPolizadlls { get; set; }

    public string? IdentificadorPolizafinanciera { get; set; }
}
