using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespConvenio
{
    public int IdArea { get; set; }

    public int IdConvenio { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdDestino { get; set; }

    public DateTime? HoraCarga { get; set; }

    public decimal? TiempoCarga { get; set; }

    public decimal? TiempoEsperaSalida { get; set; }

    public decimal? TiempoEstimadoEntrega { get; set; }

    public decimal? TiempoDescarga { get; set; }

    public int? IdProducto { get; set; }

    public decimal? TiempoFinViaje { get; set; }
}
