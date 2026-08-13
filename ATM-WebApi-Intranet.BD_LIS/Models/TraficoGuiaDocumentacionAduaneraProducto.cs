using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaDocumentacionAduaneraProducto
{
    public int? IdArea { get; set; }

    public int? NoGuia { get; set; }

    public int? IdProducto { get; set; }

    public int? IdDocAduanero { get; set; }

    public int? Consecutivo { get; set; }
}
