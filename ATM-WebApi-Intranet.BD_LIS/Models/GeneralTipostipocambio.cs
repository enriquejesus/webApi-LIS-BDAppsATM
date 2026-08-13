using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralTipostipocambio
{
    public int IdTipocambio { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<GeneralTipocambio> GeneralTipocambios { get; set; } = new List<GeneralTipocambio>();
}
