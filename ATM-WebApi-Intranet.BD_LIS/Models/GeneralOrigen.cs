using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralOrigen
{
    public string ClaveOrigen { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Status { get; set; } = null!;
}
