using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class IntercompaniaMovimiento
{
    public int Id { get; set; }

    public int? TipoMov { get; set; }

    public bool? Procesado { get; set; }

    public int? IdArea { get; set; }

    public int? NoGuia { get; set; }

    public int? IdRecepfactdet { get; set; }

    public bool? GeneroCcobro { get; set; }

    public bool? GeneroCxp { get; set; }

    public virtual IntercompaniaTipoMov? TipoMovNavigation { get; set; }
}
