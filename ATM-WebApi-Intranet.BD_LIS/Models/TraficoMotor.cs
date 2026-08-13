using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoMotor
{
    public int IdTipoMotor { get; set; }

    public string? DescMotor { get; set; }

    public decimal? RendMotor { get; set; }

    public decimal? RendMotorFull { get; set; }

    public decimal? TipoCargado { get; set; }

    public decimal? TipoVacio { get; set; }

    public decimal? TipoTractor { get; set; }

    public int EsThermo { get; set; }

    public decimal RendCiclo { get; set; }

    public decimal RendContinuo { get; set; }

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();

    public virtual ICollection<TraficoRendimientoMotor> TraficoRendimientoMotors { get; set; } = new List<TraficoRendimientoMotor>();

    public virtual ICollection<TraficoRutaVale> TraficoRutaVales { get; set; } = new List<TraficoRutaVale>();
}
