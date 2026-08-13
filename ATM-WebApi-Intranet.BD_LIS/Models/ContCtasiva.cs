using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCtasiva
{
    public int IdCtasivas { get; set; }

    public int IdCuenta { get; set; }

    public int IdTipoasiento { get; set; }

    public int IdConfigcuenta { get; set; }

    public int IdIva { get; set; }

    public int IdEmpresa { get; set; }

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;

    public virtual GeneralIva IdIvaNavigation { get; set; } = null!;

    public virtual ContTipoasiento IdTipoasientoNavigation { get; set; } = null!;
}
