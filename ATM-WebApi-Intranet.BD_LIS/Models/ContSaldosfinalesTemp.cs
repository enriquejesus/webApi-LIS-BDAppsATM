using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContSaldosfinalesTemp
{
    public int NumPartida { get; set; }

    public int? IdCuenta { get; set; }

    public decimal? SaldoFinal { get; set; }

    public int? Natcuenta { get; set; }

    public int? IdCentrocosto { get; set; }

    public string? Centrocosto { get; set; }

    public int? IdEjercicio { get; set; }

    public int? IdClasificacion { get; set; }

    public string? NumCuentaFull { get; set; }

    public string? DescripcionRango { get; set; }

    public string? DescripcionCuenta { get; set; }
}
