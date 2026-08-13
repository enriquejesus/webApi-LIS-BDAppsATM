using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class EntidadFederativaOpe
{
    public int Id { get; set; }

    public string EntidadFederativa { get; set; } = null!;

    public string? EntidadFederativaCorrecta { get; set; }
}
