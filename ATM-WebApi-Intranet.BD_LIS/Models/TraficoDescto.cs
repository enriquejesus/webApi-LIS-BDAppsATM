using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoDescto
{
    public int IdDescto { get; set; }

    public string NumDescto { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public decimal PorcRet { get; set; }

    public decimal PorcIva { get; set; }
}
