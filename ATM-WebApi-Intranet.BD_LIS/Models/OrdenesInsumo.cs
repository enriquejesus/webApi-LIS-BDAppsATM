using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class OrdenesInsumo
{
    public int IdOrden { get; set; }

    public int? IdRazon { get; set; }

    public string? IdServicio { get; set; }

    public string? Estado { get; set; }

    public string IdUnidad { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string? Nombre { get; set; }

    public decimal? CostoManoObra { get; set; }

    public decimal? CostoInsumos { get; set; }

    public decimal? CostoMoExt { get; set; }

    public decimal? CostoInsumosExt { get; set; }

    public DateTime FechaInicio { get; set; }

    public string IdComponente { get; set; } = null!;
}
