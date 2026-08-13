using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Lissystem
{
    public int IdVersion { get; set; }

    public int System { get; set; }

    public string NumVersion { get; set; } = null!;

    public string NumRelease1 { get; set; } = null!;

    public string NumRelease2 { get; set; } = null!;

    public string? NumCambio { get; set; }

    public string? Versionsw { get; set; }

    public string Seguridadsw { get; set; } = null!;

    public int? PreLis { get; set; }

    public string? Modulo { get; set; }

    public int? Adminpre { get; set; }

    public DateTime? Fecha { get; set; }
}
