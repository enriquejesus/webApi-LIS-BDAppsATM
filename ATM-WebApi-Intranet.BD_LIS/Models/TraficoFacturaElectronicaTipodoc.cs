using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoFacturaElectronicaTipodoc
{
    public int TipoDoc { get; set; }

    public string DescTipoDoc { get; set; } = null!;
}
