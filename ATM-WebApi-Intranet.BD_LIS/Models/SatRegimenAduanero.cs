using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatRegimenAduanero
{
    public int IdRegimenAduanero { get; set; }

    public string Clave { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string ImpoExpo { get; set; } = null!;

    public string Estatus { get; set; } = null!;
}
