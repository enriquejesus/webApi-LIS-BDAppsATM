using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContModulo
{
    public int IdModulo { get; set; }

    public string? Descripcion { get; set; }

    public string? DescripcionCorta { get; set; }

    public int? Consecutivo { get; set; }

    public int? InicioConsec { get; set; }

    public int IdTipocont { get; set; }

    public int IdCierreMensual { get; set; }

    public byte GeneraPoliza { get; set; }

    public int? ConfiguracionFinanciera { get; set; }

    public int? ConfiguracionFiscal { get; set; }

    public int? ConfigcontableIdModulo { get; set; }

    public virtual ICollection<ContAsigModulo> ContAsigModulos { get; set; } = new List<ContAsigModulo>();

    public virtual ICollection<ContModulosDocumento> ContModulosDocumentos { get; set; } = new List<ContModulosDocumento>();

    public virtual ICollection<ContPolizaSeries> ContPolizaSeries { get; set; } = new List<ContPolizaSeries>();

    public virtual ICollection<ContPoliza> ContPolizas { get; set; } = new List<ContPoliza>();

    public virtual ContTipoContabilidad IdTipocontNavigation { get; set; } = null!;

    public virtual ICollection<LisAgrupadorTipoPoliza> LisAgrupadorTipoPolizas { get; set; } = new List<LisAgrupadorTipoPoliza>();
}
