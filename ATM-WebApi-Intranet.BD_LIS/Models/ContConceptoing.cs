using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConceptoing
{
    public int IdConceptoing { get; set; }

    public int IdCuenta { get; set; }

    public int IdTipoasiento { get; set; }

    public int IdConfigcuenta { get; set; }

    public int IdOtro { get; set; }

    public int IdEmpresa { get; set; }

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;

    public virtual TraficoFactOtro IdOtroNavigation { get; set; } = null!;

    public virtual ContTipoasiento IdTipoasientoNavigation { get; set; } = null!;
}
