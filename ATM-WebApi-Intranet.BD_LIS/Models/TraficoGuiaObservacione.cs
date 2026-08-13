using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaObservacione
{
    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public int Consecutivo { get; set; }

    public string Campo1 { get; set; } = null!;

    public string Campo2 { get; set; } = null!;

    public string Campo3 { get; set; } = null!;

    public string Campo4 { get; set; } = null!;

    public string Campo5 { get; set; } = null!;

    public string Campo6 { get; set; } = null!;

    public int Tipo { get; set; }

    public int IdConcepto { get; set; }

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;
}
