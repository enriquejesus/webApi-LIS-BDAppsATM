using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaFleteFraccionado
{
    public int IdConsecutivo { get; set; }

    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public string NumGuia { get; set; } = null!;

    public string NumGuiaAsignado { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public decimal MontoUnitarioOriginal { get; set; }

    public decimal MontoUnitarioModificado { get; set; }

    public decimal SubtotalOriginal { get; set; }

    public decimal SubtotalModificado { get; set; }

    public decimal IvaModificado { get; set; }

    public decimal IvaTotal { get; set; }

    public decimal RetencionOriginal { get; set; }

    public decimal RetencionModificado { get; set; }

    public decimal TotalModificado { get; set; }

    public decimal TotalOriginal { get; set; }

    public int IdOtro { get; set; }

    public int Consecutivo { get; set; }

    public int? ConcepStatus { get; set; }

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;
}
