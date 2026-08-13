using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosRelacionpago
{
    public int IdTercero { get; set; }

    public int IdTipoRuta { get; set; }

    public int? IdTipoPago { get; set; }

    public virtual TercerosTipoPago? IdTipoPagoNavigation { get; set; }
}
