using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmOste
{
    public int IdVale { get; set; }

    public int IdOrden { get; set; }

    public string Descripcion { get; set; } = null!;

    public DateTime FechaInicio { get; set; }

    public string? Estado { get; set; }

    public int? IdProveedor { get; set; }

    public int Status { get; set; }

    public string? Nombre { get; set; }

    public string IdUnidad { get; set; } = null!;

    public string? Observaciones { get; set; }

    public decimal? CostoInsumos { get; set; }

    public decimal? CostoManoObra { get; set; }

    public string? IdComponente { get; set; }

    public int Consecutivo { get; set; }

    public string? Familia { get; set; }
}
