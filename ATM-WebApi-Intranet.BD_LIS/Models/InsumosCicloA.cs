using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InsumosCicloA
{
    public decimal IdArea { get; set; }

    public decimal IdAlmacen { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public string? TypeCiclo { get; set; }

    public decimal? NumCiclo { get; set; }

    public string? UnidadMedida { get; set; }
}
