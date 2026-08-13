using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatTipoRemolque
{
    public int IdTipoRemolque { get; set; }

    public string ClaveTipoRemolque { get; set; } = null!;

    public string DescripcionTipoRemolque { get; set; } = null!;

    public string EstatusTipoRemolque { get; set; } = null!;

    public virtual ICollection<MttoTiposUnidade> MttoTiposUnidades { get; set; } = new List<MttoTiposUnidade>();
}
