using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTarifaforaneogrupoplaza
{
    public int IdGrupoplazas { get; set; }

    public int IdTarifaforaneo { get; set; }

    public string Observaciones { get; set; } = null!;

    public virtual ICollection<ConsTarifaforaneogrupoplazasdet> ConsTarifaforaneogrupoplazasdets { get; set; } = new List<ConsTarifaforaneogrupoplazasdet>();

    public virtual ConsTarifaforaneo IdTarifaforaneoNavigation { get; set; } = null!;
}
