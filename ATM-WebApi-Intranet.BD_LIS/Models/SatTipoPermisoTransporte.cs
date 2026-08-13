using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatTipoPermisoTransporte
{
    public int IdTipoPermiso { get; set; }

    public string ClaveTipoPermiso { get; set; } = null!;

    public string DescripcionPermiso { get; set; } = null!;

    public string ClaveTransporte { get; set; } = null!;

    public string EstatusTipoPermiso { get; set; } = null!;

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();
}
