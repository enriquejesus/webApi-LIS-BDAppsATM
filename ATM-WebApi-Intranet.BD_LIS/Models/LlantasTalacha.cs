using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasTalacha
{
    public string IdUnidad { get; set; } = null!;

    public string NoEconomico { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public decimal? Costo { get; set; }

    public int? Operador { get; set; }

    public string? Lugar { get; set; }

    public string? Referencia { get; set; }

    public string? Proveedor { get; set; }

    public int NoRenovado { get; set; }

    public int Tiporeparacion { get; set; }

    public string? Observaciones { get; set; }

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;

    public virtual Llanta NoEconomicoNavigation { get; set; } = null!;

    public virtual PersonalPersonal? OperadorNavigation { get; set; }
}
