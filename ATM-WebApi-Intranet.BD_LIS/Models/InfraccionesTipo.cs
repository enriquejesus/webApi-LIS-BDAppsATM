using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InfraccionesTipo
{
    public int IdTipo { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<AccidentesInfraccione> AccidentesInfracciones { get; set; } = new List<AccidentesInfraccione>();
}
