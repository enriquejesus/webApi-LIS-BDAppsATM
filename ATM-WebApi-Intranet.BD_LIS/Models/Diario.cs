using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Diario
{
    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? IdDolly { get; set; }

    public string? LoV { get; set; }

    public bool? Extintor { get; set; }

    public bool? Refaccion { get; set; }

    public string? Nombre { get; set; }

    public DateTime? Fecha { get; set; }

    public string? EoS { get; set; }

    public string? DescPlaza { get; set; }

    public string? Expr1 { get; set; }

    public string? Observaciones { get; set; }
}
