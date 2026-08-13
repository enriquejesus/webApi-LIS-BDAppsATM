using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalPersonalJornadum
{
    public int IdJornada { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string ClaveSat { get; set; } = null!;
}
