using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoRespfallaorden
{
    public int IdRespfallaorden { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<MttoEvaluacionorden> MttoEvaluacionordens { get; set; } = new List<MttoEvaluacionorden>();
}
