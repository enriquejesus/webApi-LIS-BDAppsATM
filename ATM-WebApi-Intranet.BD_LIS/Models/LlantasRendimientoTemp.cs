using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasRendimientoTemp
{
    public string IdMarca { get; set; } = null!;

    public decimal CostoRenovado { get; set; }

    public int NoRenovado { get; set; }

    public string Nombre { get; set; } = null!;

    public string NoEconomico { get; set; } = null!;

    public int DifKms { get; set; }

    public decimal DifProfundidad { get; set; }
}
