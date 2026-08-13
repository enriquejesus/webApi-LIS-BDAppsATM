using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralTipoArticulo
{
    public int IdArticulo { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<GeneralFamilia> GeneralFamilia { get; set; } = new List<GeneralFamilia>();
}
