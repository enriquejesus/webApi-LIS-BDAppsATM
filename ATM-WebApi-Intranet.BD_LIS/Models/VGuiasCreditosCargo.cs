using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VGuiasCreditosCargo
{
    public int NoGuia { get; set; }

    public int IdArea { get; set; }

    public decimal? Cargos { get; set; }

    public decimal? Creditos { get; set; }
}
