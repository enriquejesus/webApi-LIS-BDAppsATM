using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoEvaluacionorden
{
    public int IdRespfallaorden { get; set; }

    public int IdEvaluacionorden { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual MttoRespfallaorden IdRespfallaordenNavigation { get; set; } = null!;
}
