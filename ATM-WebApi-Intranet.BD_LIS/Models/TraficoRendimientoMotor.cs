using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRendimientoMotor
{
    public int IdTipoMotor { get; set; }

    public int IdRendimiento { get; set; }

    public string Combina { get; set; } = null!;

    public decimal RendVacio { get; set; }

    public decimal RendCargado { get; set; }

    public decimal? RendFullVacio { get; set; }

    public decimal? RendFullCargado { get; set; }

    public decimal? RendVsen { get; set; }

    public decimal? RendVfull { get; set; }

    public virtual TraficoRendimiento IdRendimientoNavigation { get; set; } = null!;

    public virtual TraficoMotor IdTipoMotorNavigation { get; set; } = null!;
}
