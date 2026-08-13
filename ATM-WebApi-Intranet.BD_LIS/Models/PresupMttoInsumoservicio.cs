using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupMttoInsumoservicio
{
    public int Ejercicio { get; set; }

    public int Renglon { get; set; }

    public string? IdInsumo { get; set; }

    public string? IdServicio { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? Costo { get; set; }
}
