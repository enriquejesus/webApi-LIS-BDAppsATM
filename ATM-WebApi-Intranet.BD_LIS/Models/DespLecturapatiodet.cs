using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespLecturapatiodet
{
    public int IdLectpatiodet { get; set; }

    public int IdLectpatio { get; set; }

    public string IdLinea { get; set; } = null!;

    public string IdRemolque { get; set; } = null!;

    public DateTime? Fecha { get; set; }

    public decimal Cantidad { get; set; }

    public decimal? HrsTotal { get; set; }

    public decimal HrsTrabajadas { get; set; }

    public decimal Temperatura { get; set; }

    public string Cargadovacio { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual DespLecturapatio IdLectpatioNavigation { get; set; } = null!;
}
