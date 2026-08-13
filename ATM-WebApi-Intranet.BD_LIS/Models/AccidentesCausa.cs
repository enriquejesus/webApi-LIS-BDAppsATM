using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AccidentesCausa
{
    public int IdCausa { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<AccidentesEvaluacion> AccidentesEvaluacions { get; set; } = new List<AccidentesEvaluacion>();
}
