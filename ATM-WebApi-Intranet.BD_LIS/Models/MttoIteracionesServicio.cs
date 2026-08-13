using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoIteracionesServicio
{
    public int IdIteracion { get; set; }

    public string IdServicio { get; set; } = null!;

    public int Id { get; set; }

    public virtual MttoIteracione IdIteracionNavigation { get; set; } = null!;

    public virtual MttoServicio IdServicioNavigation { get; set; } = null!;
}
