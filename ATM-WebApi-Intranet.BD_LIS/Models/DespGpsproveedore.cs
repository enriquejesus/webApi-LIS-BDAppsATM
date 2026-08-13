using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespGpsproveedore
{
    public string? ProveedorGps { get; set; }

    public string? CompañiaAuten { get; set; }

    public string? LoginAuten { get; set; }

    public string? PasswordAuten { get; set; }

    public string? TokenSecur { get; set; }

    public string? Url { get; set; }

    public DateTime? FechaUltimoActualizo { get; set; }

    public int? IdMaxPosicion { get; set; }

    public string? SecretKey { get; set; }
}
