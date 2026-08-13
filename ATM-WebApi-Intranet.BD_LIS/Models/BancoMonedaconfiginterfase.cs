using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoMonedaconfiginterfase
{
    public int IdMonedaconfig { get; set; }

    public int IdBco { get; set; }

    public int IdTipoMoneda { get; set; }

    public string? MonedaInterfase { get; set; }

    public virtual BancoBanco IdBcoNavigation { get; set; } = null!;
}
