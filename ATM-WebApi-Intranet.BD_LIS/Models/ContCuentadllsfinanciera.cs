using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCuentadllsfinanciera
{
    public int IdCuentadllsfinanciera { get; set; }

    public int? IdCuentafinanciera { get; set; }

    public int? IdCuentadlls { get; set; }

    public string? NumCuentaFormatDlls { get; set; }

    public string? NumCuentaFormatFinanciera { get; set; }

    public int IdEmpresa { get; set; }
}
