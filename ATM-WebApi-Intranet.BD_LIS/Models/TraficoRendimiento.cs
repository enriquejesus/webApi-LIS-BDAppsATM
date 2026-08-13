using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRendimiento
{
    public int IdRendimiento { get; set; }

    public string DescRendimiento { get; set; } = null!;

    public virtual ICollection<TraficoRendimientoMotor> TraficoRendimientoMotors { get; set; } = new List<TraficoRendimientoMotor>();

    public virtual ICollection<TraficoRenglonRendimiento> TraficoRenglonRendimientos { get; set; } = new List<TraficoRenglonRendimiento>();
}
