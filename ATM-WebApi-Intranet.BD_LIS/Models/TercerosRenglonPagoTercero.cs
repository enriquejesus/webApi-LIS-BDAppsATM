using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosRenglonPagoTercero
{
    public int Consecutivo { get; set; }

    public int IdSolicitudCheque { get; set; }

    public int? IdPago { get; set; }

    public decimal? MontoPago { get; set; }

    public virtual TercerosCartaPago? IdPagoNavigation { get; set; }

    public virtual TercerosSolicitudCheque IdSolicitudChequeNavigation { get; set; } = null!;
}
