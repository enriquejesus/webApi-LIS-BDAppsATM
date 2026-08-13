using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalEmpleadosNomina
{
    public int Id { get; set; }

    public int IdArea { get; set; }

    public int IdPersonal { get; set; }

    public decimal SalarioDiario { get; set; }

    public decimal SalarioBaseCotizacion { get; set; }

    public int PeriodoInicial { get; set; }

    public int PeriodoFinal { get; set; }

    public int Bimestre { get; set; }

    public DateTime FechaIngreso { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaModifico { get; set; }

    public string? IdModifico { get; set; }
}
