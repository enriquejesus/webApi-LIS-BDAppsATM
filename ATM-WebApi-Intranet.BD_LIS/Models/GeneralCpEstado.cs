using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralCpEstado
{
    public string? Cp { get; set; }

    public int? IdGenestado { get; set; }

    public virtual GeneralEstado? IdGenestadoNavigation { get; set; }
}
