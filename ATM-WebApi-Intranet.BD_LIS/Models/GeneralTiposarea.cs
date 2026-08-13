using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralTiposarea
{
    public int TipoArea { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<GeneralArea> IdAreas { get; set; } = new List<GeneralArea>();
}
