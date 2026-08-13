using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DetalleOrdenInsumo
{
    public string? IdServicio { get; set; }

    public DateTime FechaInicio { get; set; }

    public string? Estado { get; set; }

    public string IdUnidad { get; set; } = null!;

    public string IdComponente { get; set; } = null!;

    public int IdAccion { get; set; }

    public decimal? CostoInsumos { get; set; }

    public int? NoVeces { get; set; }

    public decimal? CostoManoObra { get; set; }

    public decimal? CostoMoExt { get; set; }

    public int IdOrden { get; set; }
}
