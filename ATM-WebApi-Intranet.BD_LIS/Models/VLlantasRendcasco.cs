using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VLlantasRendcasco
{
    public int IdCircuito { get; set; }

    public string NombreCircuito { get; set; } = null!;

    public string IdMarca { get; set; } = null!;

    public string Marca { get; set; } = null!;

    public int IdTipo { get; set; }

    public string Modelo { get; set; } = null!;

    public int IdMedida { get; set; }

    public string Medida { get; set; } = null!;

    public decimal? KmsxProf { get; set; }
}
