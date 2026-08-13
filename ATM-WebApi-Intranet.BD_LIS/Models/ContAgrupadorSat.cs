using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContAgrupadorSat
{
    public int IdAgrupador { get; set; }

    public int? IdPadre { get; set; }

    public int IdCatAgrupa { get; set; }

    public int NivelSat { get; set; }

    public string IdCodigo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
