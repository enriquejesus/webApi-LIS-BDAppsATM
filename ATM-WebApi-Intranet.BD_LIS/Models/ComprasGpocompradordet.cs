using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasGpocompradordet
{
    public int IdGpocomprador { get; set; }

    public string IdComprador { get; set; } = null!;

    public virtual ComprasGpocomprador IdGpocompradorNavigation { get; set; } = null!;
}
