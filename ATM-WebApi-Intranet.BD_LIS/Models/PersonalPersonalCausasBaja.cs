using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalPersonalCausasBaja
{
    public int IdCausaBaja { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Clave { get; set; } = null!;
}
