using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConvenioRegimenAduanero
{
    public int? IdCliente { get; set; }

    public int? IdConvenio { get; set; }

    public int? IdArea { get; set; }

    public int? IdRegimenAduanero { get; set; }
}
