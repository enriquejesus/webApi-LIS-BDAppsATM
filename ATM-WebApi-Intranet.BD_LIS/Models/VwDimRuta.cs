using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VwDimRuta
{
    public int IdRuta { get; set; }

    public string NombreRuta { get; set; } = null!;

    public int KmsRuta { get; set; }

    public string EstatusRuta { get; set; } = null!;
}
