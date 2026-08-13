using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralDiasFestivo
{
    public int Mes { get; set; }

    public int Dia { get; set; }

    public string Descripcion { get; set; } = null!;
}
