using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRetroactivoDet
{
    public int IdRetroactivo { get; set; }

    public int IdConsecutivo { get; set; }

    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public string? NumGuia { get; set; }

    public virtual TraficoRetroactivo IdRetroactivoNavigation { get; set; } = null!;

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;
}
