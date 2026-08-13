using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VFacturasPoliza
{
    public int IdRecepfact { get; set; }

    public int IdFactura { get; set; }

    public int TipoOrigen { get; set; }

    public string Origen { get; set; } = null!;

    public int? IdXml { get; set; }

    public string? Uuid { get; set; }

    public int? IdXml2 { get; set; }

    public string Uuid2 { get; set; } = null!;
}
