using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VKardexOtrosmodulo
{
    public int? Operador { get; set; }

    public string Modulo { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public int Area { get; set; }

    public string? Folio { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? Importe { get; set; }

    public string? Observaciones { get; set; }
}
