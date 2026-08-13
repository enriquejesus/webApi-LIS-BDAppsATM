using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoUnidadRutum
{
    public int IdArea { get; set; }

    public int IdTipoRuta { get; set; }

    public int IdTipoUnidadMotriz { get; set; }

    public string Combina { get; set; } = null!;

    public decimal SalarioCargado { get; set; }

    public decimal SalarioVacio { get; set; }
}
