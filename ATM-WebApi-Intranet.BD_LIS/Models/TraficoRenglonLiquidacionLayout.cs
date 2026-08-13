using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonLiquidacionLayout
{
    public int IdRenglon { get; set; }

    public string? IdImportacionNomina { get; set; }

    public int? Anio { get; set; }

    public string? Semana { get; set; }

    public string? Operador { get; set; }

    public string? NumeroOrden { get; set; }

    public string? NumeroDespacho { get; set; }

    public DateOnly? Fecha { get; set; }

    public int? MillasCargadas { get; set; }

    public int? MillasVacias { get; set; }

    public decimal? TasaPago { get; set; }

    public string? Concepto { get; set; }

    public decimal? TotalBrutoUsd { get; set; }

    public decimal? AjusteMenos { get; set; }

    public decimal? TotalNetoUsd { get; set; }

    public decimal? TotalPesos { get; set; }

    public int? IdArea { get; set; }

    public int? NoLiquidacion { get; set; }

    public string? Estatus { get; set; }
}
