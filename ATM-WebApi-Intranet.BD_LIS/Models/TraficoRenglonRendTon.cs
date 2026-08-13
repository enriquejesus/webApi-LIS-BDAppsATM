using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonRendTon
{
    public int IdRendton { get; set; }

    public int Consecutivo { get; set; }

    public int? IdTipoMotor { get; set; }

    public int? NoEjes { get; set; }

    public decimal TonMin { get; set; }

    public decimal TonMax { get; set; }

    public decimal RendCarga { get; set; }

    public decimal RendCvacio { get; set; }

    public virtual TraficoRendTon IdRendtonNavigation { get; set; } = null!;
}
