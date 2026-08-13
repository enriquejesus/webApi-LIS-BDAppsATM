using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TipoNomina
{
    public int IdTipoNomina { get; set; }

    public string Descripcion { get; set; } = null!;

    public int DiaInicio { get; set; }

    public int DiaFin { get; set; }
}
