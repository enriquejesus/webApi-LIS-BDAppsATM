using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmDetalleOrden
{
    public string? Familia { get; set; }

    public DateTime FechaInicio { get; set; }

    public int IdOrden { get; set; }

    public string Razon { get; set; } = null!;

    public string IdUnidad { get; set; } = null!;

    public string IdComponente { get; set; } = null!;

    public string? Nombre { get; set; }

    public decimal? CostoInsumos { get; set; }

    public string? Componente { get; set; }

    public string? Estado { get; set; }

    public int IdArea { get; set; }
}
