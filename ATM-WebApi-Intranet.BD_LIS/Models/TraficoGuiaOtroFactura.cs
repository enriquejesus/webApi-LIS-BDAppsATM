using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaOtroFactura
{
    public int IdConsecutivo { get; set; }

    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public string NumGuiaAsignado { get; set; } = null!;

    public decimal Monto { get; set; }

    public decimal MontoIvaOtro { get; set; }

    public int IdOtro { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public decimal MontoRetencion { get; set; }

    public decimal Total { get; set; }

    public decimal FactorRetencion { get; set; }

    public int Consecutivo { get; set; }

    public int Tipo { get; set; }

    public string? Clasificacion { get; set; }

    public int ConsecOtro { get; set; }

    public string NumGuiacp { get; set; } = null!;
}
