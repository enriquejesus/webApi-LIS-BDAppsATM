using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigReportesGruposDet
{
    public int IdDetalle { get; set; }

    public int IdGrupo { get; set; }

    public int IdCuenta { get; set; }

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;

    public virtual ContConfigReportesGrupo IdGrupoNavigation { get; set; } = null!;
}
