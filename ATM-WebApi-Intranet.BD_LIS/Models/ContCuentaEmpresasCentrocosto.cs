using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCuentaEmpresasCentrocosto
{
    public int IdContCuentaEmpresasCentrocosto { get; set; }

    public int IdContCuentaEmpresas { get; set; }

    public int TipoCentroCosto { get; set; }

    public int IdCentrocostoClase { get; set; }

    public virtual ContCentrocostoClase IdCentrocostoClaseNavigation { get; set; } = null!;

    public virtual ContTipoCentrocosto TipoCentroCostoNavigation { get; set; } = null!;
}
