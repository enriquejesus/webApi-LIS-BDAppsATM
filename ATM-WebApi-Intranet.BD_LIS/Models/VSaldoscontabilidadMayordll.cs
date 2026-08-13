using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VSaldoscontabilidadMayordll
{
    public int IdEstructuraCuenta { get; set; }

    public string Area { get; set; } = null!;

    public DateTime? FechaPeriodo { get; set; }

    public decimal? SaldoActual { get; set; }

    public decimal? Movimientos { get; set; }

    public decimal? MovCargos { get; set; }

    public decimal? MovAbonos { get; set; }

    public string Cuenta { get; set; } = null!;

    public string Subcuenta { get; set; } = null!;

    public string Auxiliar1 { get; set; } = null!;

    public decimal? MovCargoAcum { get; set; }

    public decimal? MovAbonoAcum { get; set; }

    public decimal? SaldoCuentaInicial { get; set; }

    public decimal? SaldoAcumulado { get; set; }

    public decimal? SaldoAcumuladoMesAnt { get; set; }

    public string? DescripcionCuenta { get; set; }
}
