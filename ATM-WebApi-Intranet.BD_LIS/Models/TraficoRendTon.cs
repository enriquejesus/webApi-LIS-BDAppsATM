using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRendTon
{
    public int IdTipoMotor { get; set; }

    public int IdRendton { get; set; }

    public int NoEjes { get; set; }

    public int IdRuta { get; set; }

    public string? Todo { get; set; }

    public int? IdTipoRuta { get; set; }

    public decimal? RendMin { get; set; }

    public decimal? RendMax { get; set; }

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual ICollection<TraficoRenglonRendTon> TraficoRenglonRendTons { get; set; } = new List<TraficoRenglonRendTon>();
}
