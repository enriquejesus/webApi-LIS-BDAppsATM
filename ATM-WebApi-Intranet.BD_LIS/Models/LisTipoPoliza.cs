using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LisTipoPoliza
{
    public int IdTipoPoliza { get; set; }

    public int IdModulo { get; set; }

    public string Descripcion { get; set; } = null!;

    public string ClasificacionContable { get; set; } = null!;

    public int IdTipoPolizaSat { get; set; }

    public int IdTipocont { get; set; }

    public int IngresoEgresoFiscal { get; set; }

    public string Essaldoinicial { get; set; } = null!;

    public bool IndEditable { get; set; }

    public bool IndActivo { get; set; }

    public virtual ContTipoContabilidad IdTipocontNavigation { get; set; } = null!;

    public virtual ICollection<LisAgrupadorTipoPoliza> LisAgrupadorTipoPolizas { get; set; } = new List<LisAgrupadorTipoPoliza>();
}
