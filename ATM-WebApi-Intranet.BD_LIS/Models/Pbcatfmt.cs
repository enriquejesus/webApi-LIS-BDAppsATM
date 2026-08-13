using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Pbcatfmt
{
    public string PbfName { get; set; } = null!;

    public string PbfFrmt { get; set; } = null!;

    public short PbfType { get; set; }

    public int? PbfCntr { get; set; }
}
