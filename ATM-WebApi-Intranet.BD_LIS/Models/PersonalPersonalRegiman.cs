using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalPersonalRegiman
{
    public int IdRegimen { get; set; }

    public string? ClaveSat { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public int AsimiladoSalarios { get; set; }
}
