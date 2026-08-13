using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GuiaOtroAsig
{
    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public int Consecutivo { get; set; }

    public string? NumGuiaAsignado { get; set; }
}
