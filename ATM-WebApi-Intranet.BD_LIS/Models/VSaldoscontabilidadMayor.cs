using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VSaldoscontabilidadMayor
{
    public int IdConfigcuenta { get; set; }

    public int IdEjercicio { get; set; }

    public int IdCuenta { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Segmento1 { get; set; } = null!;

    public string Segmento2 { get; set; } = null!;

    public string Segmento3 { get; set; } = null!;

    public string Segmento4 { get; set; } = null!;

    public string Segmento5 { get; set; } = null!;

    public string Segmento6 { get; set; } = null!;

    public string NumCuentaFull { get; set; } = null!;

    public int IdRango { get; set; }

    public int IdCentrocosto { get; set; }

    public int Nivel { get; set; }

    public DateTime? FechaPeriodo { get; set; }

    public decimal? SaldoCuentaInicial { get; set; }

    public decimal? MovCargos { get; set; }

    public decimal? MovAbonos { get; set; }

    public decimal? Movimientos { get; set; }

    public int Naturaleza { get; set; }
}
