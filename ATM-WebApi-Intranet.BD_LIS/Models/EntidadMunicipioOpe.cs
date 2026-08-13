using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class EntidadMunicipioOpe
{
    public int Id { get; set; }

    public string Entidad { get; set; } = null!;

    public string Municipio { get; set; } = null!;
}
