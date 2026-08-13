using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaDescto
{
    public int IdGuiadescto { get; set; }

    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public int IdDescto { get; set; }

    public decimal MontoDesctoflete { get; set; }

    public decimal MontoDesctoiva { get; set; }

    public decimal MontoDesctoret { get; set; }

    public virtual TraficoDescto IdDesctoNavigation { get; set; } = null!;

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;
}
