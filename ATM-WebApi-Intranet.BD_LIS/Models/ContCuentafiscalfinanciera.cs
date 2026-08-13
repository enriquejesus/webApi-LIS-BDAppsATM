using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCuentafiscalfinanciera
{
    public int IdCuentafiscalfinanciera { get; set; }

    public int IdCuentafinanciera { get; set; }

    public int IdCuentafiscal { get; set; }

    public string NumCuentaFormatFiscal { get; set; } = null!;

    public string NumCuentaFormatFinanciera { get; set; } = null!;

    public int IdEmpresa { get; set; }

    public virtual ContCuentum IdCuentafinancieraNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentafiscalNavigation { get; set; } = null!;
}
