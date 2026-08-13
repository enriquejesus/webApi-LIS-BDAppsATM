using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConceptobanco
{
    public int IdConceptobancos { get; set; }

    public int IdCuenta { get; set; }

    public int IdTipoasiento { get; set; }

    public int IdConfigcuenta { get; set; }

    public int IdConcepto { get; set; }

    public virtual BancoConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;

    public virtual ContTipoasiento IdTipoasientoNavigation { get; set; } = null!;
}
