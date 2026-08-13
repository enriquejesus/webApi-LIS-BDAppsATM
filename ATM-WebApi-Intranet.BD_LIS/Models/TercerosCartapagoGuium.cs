using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosCartapagoGuium
{
    public int IdPago { get; set; }

    public int? IdArea { get; set; }

    public int NoGuia { get; set; }

    public int NoAnticipo { get; set; }

    public virtual TercerosCartaPago IdPagoNavigation { get; set; } = null!;
}
