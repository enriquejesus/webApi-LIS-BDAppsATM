using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpClasificacionProveedor
{
    public int IdClasificacion { get; set; }

    public string? Descripcion { get; set; }

    public int? TipoIva { get; set; }
}
