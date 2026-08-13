using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VLlantasRendRenovado
{
    public int IdCircuito { get; set; }

    public string NombreCircuito { get; set; } = null!;

    public int? NoRenovado { get; set; }

    public string IdMarcaRenovado { get; set; } = null!;

    public string Marca { get; set; } = null!;

    public int IdModeloRenovado { get; set; }

    public string Modelo { get; set; } = null!;

    public int IdMedidaRenovado { get; set; }

    public string Medida { get; set; } = null!;

    public decimal? KmsxProf { get; set; }
}
