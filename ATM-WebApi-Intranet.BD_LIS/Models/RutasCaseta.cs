using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RutasCaseta
{
    public int IdRuta { get; set; }

    public int IdCaseta { get; set; }

    public int NoDeEjes { get; set; }

    public decimal Tarifas { get; set; }

    public string DescCaseta { get; set; } = null!;
}
