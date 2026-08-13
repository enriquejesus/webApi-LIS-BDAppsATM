using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FormatoPdf
{
    public int IdFormatoPdf { get; set; }

    public string NombreReporte { get; set; } = null!;

    public string? Ruta { get; set; }

    public string? Estatus { get; set; }

    public string? Codigo { get; set; }

    public bool? ImprimeFactura { get; set; }

    public bool? ImprimePoliza { get; set; }

    public string? FormatoFecha { get; set; }
}
