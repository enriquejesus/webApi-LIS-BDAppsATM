using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpDocRecibido
{
    public int IdDocRecibido { get; set; }

    public string DescDocRecibido { get; set; } = null!;

    public int DocOriginal { get; set; }
}
