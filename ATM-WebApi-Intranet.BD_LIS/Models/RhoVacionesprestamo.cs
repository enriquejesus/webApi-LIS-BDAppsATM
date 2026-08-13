using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoVacionesprestamo
{
    public int IdVacaciones { get; set; }

    public int IdPrestamo { get; set; }

    public decimal MontoDescto { get; set; }
}
