using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpRecepfactMulticonceptoTipoMonto
{
    public int TipoDoc { get; set; }

    public int TipoMonto { get; set; }

    public string MontoDescripcion { get; set; } = null!;

    public decimal? ValorDoc { get; set; }
}
