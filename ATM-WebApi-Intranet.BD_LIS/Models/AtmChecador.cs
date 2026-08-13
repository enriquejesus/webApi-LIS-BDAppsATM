using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmChecador
{
    public int No { get; set; }

    public int IdPersonal { get; set; }

    public DateTime Fechach { get; set; }

    public string Tipo { get; set; } = null!;

    public string? Obs { get; set; }
}
