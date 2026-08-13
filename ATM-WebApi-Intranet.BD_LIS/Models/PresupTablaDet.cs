using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupTablaDet
{
    public int IdIndice { get; set; }

    public int Ejercicio { get; set; }

    public int IdTabla { get; set; }

    public decimal? Periodo1 { get; set; }

    public string? Observaciones { get; set; }

    public decimal? Periodo2 { get; set; }

    public decimal? Periodo3 { get; set; }

    public decimal? Periodo4 { get; set; }

    public decimal? Periodo5 { get; set; }

    public decimal? Periodo6 { get; set; }

    public decimal? Periodo7 { get; set; }

    public decimal? Periodo8 { get; set; }

    public decimal? Periodo9 { get; set; }

    public decimal? Periodo10 { get; set; }

    public decimal? Periodo11 { get; set; }

    public decimal? Periodo12 { get; set; }

    public decimal? Periodo13 { get; set; }

    public decimal? Periodo14 { get; set; }

    public decimal? Periodo15 { get; set; }

    public decimal? Periodo16 { get; set; }

    public virtual PresupTabla IdTablaNavigation { get; set; } = null!;
}
