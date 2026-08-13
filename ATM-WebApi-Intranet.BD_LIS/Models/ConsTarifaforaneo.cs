using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTarifaforaneo
{
    public int IdTarifaforaneo { get; set; }

    public int IdTarifa { get; set; }

    public int IdAreaOrigenforaneo { get; set; }

    public int IdAreaDestinoforaneo { get; set; }

    public string Observaciones { get; set; } = null!;

    public int ClaseUnidadMedida { get; set; }

    public virtual ICollection<ConsTarifaforaneodestino> ConsTarifaforaneodestinos { get; set; } = new List<ConsTarifaforaneodestino>();

    public virtual ICollection<ConsTarifaforaneodet> ConsTarifaforaneodets { get; set; } = new List<ConsTarifaforaneodet>();

    public virtual ICollection<ConsTarifaforaneogrupoplaza> ConsTarifaforaneogrupoplazas { get; set; } = new List<ConsTarifaforaneogrupoplaza>();

    public virtual GeneralArea IdAreaDestinoforaneoNavigation { get; set; } = null!;

    public virtual GeneralArea IdAreaOrigenforaneoNavigation { get; set; } = null!;

    public virtual ConsTarifa IdTarifaNavigation { get; set; } = null!;
}
