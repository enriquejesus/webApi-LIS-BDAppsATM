using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmMeta
{
    public int? NoMeta { get; set; }

    public string? IdGrupo { get; set; }

    public string? Descripcion { get; set; }

    public string? Formula { get; set; }

    public string? UMedida { get; set; }

    public string? Frecuencia { get; set; }

    public string? Prioridad { get; set; }

    public string Accion { get; set; } = null!;

    public string EstSug { get; set; } = null!;

    public string Evidencia { get; set; } = null!;

    public decimal? Rmin { get; set; }

    public decimal? Resp { get; set; }

    public decimal? Rmax { get; set; }

    public DateTime? Fechaentrega { get; set; }

    public string? Status { get; set; }
}
