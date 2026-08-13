using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoActividadOrden
{
    public int IdOrden { get; set; }

    public int IdArea { get; set; }

    public string IdActividad { get; set; } = null!;

    public decimal? Duracion { get; set; }

    public int? Personas { get; set; }

    public int? IdTaller { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public decimal? CostoManoObra { get; set; }

    public decimal? CostoInsumos { get; set; }

    public string? TipoReparacion { get; set; }

    public int? Pendiente { get; set; }

    public decimal? CostoMoExt { get; set; }

    public decimal? CostoInsumosExt { get; set; }

    public int? NoVeces { get; set; }

    public decimal DuracionFact { get; set; }

    public string EstadoActividad { get; set; } = null!;

    public virtual MttoActividad IdActividadNavigation { get; set; } = null!;

    public virtual MttoOrden MttoOrden { get; set; } = null!;
}
