using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmRuta
{
    public int IdRuta { get; set; }

    public decimal? ASencillo { get; set; }

    public decimal? AFull { get; set; }

    public string? Lts { get; set; }

    public decimal? Ltsaut { get; set; }

    public decimal? LtsautF { get; set; }

    public string? Trayectoria { get; set; }

    public string? Paradas { get; set; }
}
