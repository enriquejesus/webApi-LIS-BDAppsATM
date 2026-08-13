using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosTransferenciapago
{
    public int IdAreaviaje { get; set; }

    public int NoViaje { get; set; }

    public int NoGuia { get; set; }

    public decimal? Flete { get; set; }

    public int? IdTercero { get; set; }

    public int? IdTipoRuta { get; set; }

    public int? IdRuta { get; set; }

    public int? IdTipoPago { get; set; }

    public int? IdPago { get; set; }

    public int NoTransferencia { get; set; }

    public string Referencia { get; set; } = null!;

    public decimal? PorcFlete { get; set; }

    public virtual TercerosTransferencium NoTransferenciaNavigation { get; set; } = null!;
}
