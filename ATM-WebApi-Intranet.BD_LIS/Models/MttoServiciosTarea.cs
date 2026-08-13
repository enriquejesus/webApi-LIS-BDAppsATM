using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoServiciosTarea
{
    public int IdServiciosTareas { get; set; }

    public string IdServicio { get; set; } = null!;

    public int IdTarea { get; set; }

    public virtual MttoServicio IdServicioNavigation { get; set; } = null!;

    public virtual MttoTarea IdTareaNavigation { get; set; } = null!;
}
