using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoPlazaconfiginterfase
{
    public int IdPlazaconfig { get; set; }

    public int? IdBco { get; set; }

    public int? IdPlaza { get; set; }

    public string? PlazaInterfase { get; set; }

    public virtual BancoBanco? IdBcoNavigation { get; set; }
}
