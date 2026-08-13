using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaPedimento
{
    public int IdGuiaPedimento { get; set; }

    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public string NumPedimento { get; set; } = null!;

    public int IdOtro { get; set; }

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;
}
