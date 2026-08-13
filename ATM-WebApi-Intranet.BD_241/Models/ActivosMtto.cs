using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class ActivosMtto
{
    public string IdActivo { get; set; } = null!;

    public int TipoActivo { get; set; }

    public bool EstaBaja { get; set; }

    public int? IdConfigActual { get; set; }

    public virtual ConfiguracionesMtto? IdConfigActualNavigation { get; set; }
}
