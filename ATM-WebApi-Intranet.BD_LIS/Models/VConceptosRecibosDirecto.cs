using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VConceptosRecibosDirecto
{
    public int IdConcepto { get; set; }

    public string ClaveSat { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string Estatus { get; set; } = null!;

    public string Fuente { get; set; } = null!;
}
