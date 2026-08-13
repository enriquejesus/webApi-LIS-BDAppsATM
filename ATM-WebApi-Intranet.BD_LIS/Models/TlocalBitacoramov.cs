using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalBitacoramov
{
    public int Consecutivo { get; set; }

    public int IdMovimiento { get; set; }

    public int IdStatus { get; set; }

    public DateTime FIniMov { get; set; }

    public DateTime? FFinMov { get; set; }

    public string? Observaciones { get; set; }

    public int Id { get; set; }

    public virtual TlocalMovimiento IdMovimientoNavigation { get; set; } = null!;

    public virtual DespPuntointere IdNavigation { get; set; } = null!;

    public virtual TlocalStatusmov IdStatusNavigation { get; set; } = null!;
}
