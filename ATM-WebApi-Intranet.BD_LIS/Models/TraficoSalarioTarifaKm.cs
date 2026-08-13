using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSalarioTarifaKm
{
    public int IdSalario { get; set; }

    public int Kms { get; set; }

    public decimal TarifaPemex { get; set; }

    public string UsuarioIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public virtual TraficoSalario IdSalarioNavigation { get; set; } = null!;
}
