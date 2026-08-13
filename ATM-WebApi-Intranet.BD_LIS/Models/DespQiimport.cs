using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespQiimport
{
    public int CompanyId { get; set; }

    public string Command { get; set; } = null!;
}
