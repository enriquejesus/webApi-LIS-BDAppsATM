using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespContratoPrograma
{
    public int IdContratoprograma { get; set; }

    public int IdContrato { get; set; }

    public int? Mes { get; set; }

    public int? Anio { get; set; }

    public int CantPrograma { get; set; }

    public DateTime? FechaInicial { get; set; }

    public DateTime? FechaFinal { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual DespContrato IdContratoNavigation { get; set; } = null!;
}
