using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoMotivosSalidum
{
    public int IdMotivoSalida { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<MttoEntrega> MttoEntregas { get; set; } = new List<MttoEntrega>();
}
