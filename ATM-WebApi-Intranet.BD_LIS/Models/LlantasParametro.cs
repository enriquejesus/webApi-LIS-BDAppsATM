using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasParametro
{
    public int ProfLibreAviso { get; set; }

    public int IdArea { get; set; }

    public int ProfDireccionAviso { get; set; }

    public int ProfTraccionAviso { get; set; }

    public int? CicloRevision { get; set; }

    public int? ConsecutivoEconomico { get; set; }

    public string? ConsecutivoLlantas { get; set; }

    public int? ProfTraccion { get; set; }

    public int? ProfLibre { get; set; }

    public int? ProfDireccion { get; set; }

    public string? TipoProfundidad { get; set; }

    public decimal? CostoTalacha { get; set; }

    public int? Seleccionado { get; set; }
}
