using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoConfirmacionesPendiente
{
    public int IdConfirmacion { get; set; }

    public string CodigoConfirmacion { get; set; } = null!;

    public string CodigoSeguridad { get; set; } = null!;

    public string? IdUnidad { get; set; }

    public string? IdServicio { get; set; }

    public DateTime? FechaServicio { get; set; }

    public int? IdArea { get; set; }

    public string? EsAtrasada { get; set; }

    public string? Estado { get; set; }

    public int? IdHistograma { get; set; }
}
