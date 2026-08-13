using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralCondicionesPago
{
    public int IdCondicion { get; set; }

    public string Descripcion { get; set; } = null!;
}
