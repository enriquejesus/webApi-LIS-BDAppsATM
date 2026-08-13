using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralConfigdesttabla
{
    public int IdConfig { get; set; }

    public string DamTabla { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public virtual ICollection<GeneralConfigdestcampo> GeneralConfigdestcampos { get; set; } = new List<GeneralConfigdestcampo>();
}
