using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoCausastatus
{
    public int IdCausa { get; set; }

    public int? StatusUnidad { get; set; }

    public string? IdUnidad { get; set; }

    public int? Renglon { get; set; }

    public string? Descripcion { get; set; }

    public string? DescCorta { get; set; }
}
