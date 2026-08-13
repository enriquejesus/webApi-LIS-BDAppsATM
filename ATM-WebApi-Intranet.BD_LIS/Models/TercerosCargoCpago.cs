using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosCargoCpago
{
    public int IdPago { get; set; }

    public int IdCargo { get; set; }

    public decimal MontoEgreso { get; set; }

    public decimal MontoIvaEg { get; set; }

    public string? DescEgreso { get; set; }

    public string? NumReferencia { get; set; }

    public int Consecutivo { get; set; }

    public int? IdFaltante { get; set; }

    public int? Consecfaltante { get; set; }

    public decimal MontoRetencion { get; set; }

    public virtual TercerosCargoPerm IdCargoNavigation { get; set; } = null!;

    public virtual TercerosCartaPago IdPagoNavigation { get; set; } = null!;

    public virtual TercerosFaltanteRenglon? TercerosFaltanteRenglon { get; set; }
}
