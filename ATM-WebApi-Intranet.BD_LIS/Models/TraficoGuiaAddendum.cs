using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaAddendum
{
    public int IdGuiaAddenda { get; set; }

    public int IdArea { get; set; }

    public int? NoGuia { get; set; }

    public string NumGuia { get; set; } = null!;

    public int Consecutivo { get; set; }

    public string Valor { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int Requerido { get; set; }

    public virtual TraficoGuium? TraficoGuium { get; set; }
}
