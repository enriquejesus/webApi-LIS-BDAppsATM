using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatConfiguracionAutotransporte
{
    public int IdConfiguracionAutotransporte { get; set; }

    public string ClaveNomenclatura { get; set; } = null!;

    public string DescripcionConfiguracion { get; set; } = null!;

    public string CantEjes { get; set; } = null!;

    public string CantLlantas { get; set; } = null!;

    public string EstatusConfiguracion { get; set; } = null!;

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();
}
