using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AlarmaAvisosFrecuencium
{
    public int IdFrecuencia { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<AlarmaAviso> AlarmaAvisos { get; set; } = new List<AlarmaAviso>();
}
