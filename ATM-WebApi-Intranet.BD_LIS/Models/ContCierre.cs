using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCierre
{
    public int IdCierre { get; set; }

    public int CierreMes { get; set; }

    public int CierreAno { get; set; }

    public int CierrePeriodo { get; set; }

    public virtual ICollection<ContCierreDet> ContCierreDets { get; set; } = new List<ContCierreDet>();
}
