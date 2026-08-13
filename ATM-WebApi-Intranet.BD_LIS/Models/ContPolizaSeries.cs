using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPolizaSeries
{
    public int IdPolizaserie { get; set; }

    public string IdentificadorPoliza { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateTime FechaComienzo { get; set; }

    public DateTime? FechaFin { get; set; }

    public string Periodicidad { get; set; } = null!;

    public int DiasPersonalizar { get; set; }

    public int Intervalosem { get; set; }

    public int Diasem { get; set; }

    public int Meses { get; set; }

    public int Diames { get; set; }

    public DateTime? FechaLstafectar { get; set; }

    public DateTime? FechaSigafectar { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int Periodo { get; set; }

    public string MotivoCancelacion { get; set; } = null!;

    public string ConsecutivoInterfase { get; set; } = null!;

    public string ConsolidarDetalle { get; set; } = null!;

    public decimal TotalCargo { get; set; }

    public decimal TotalAbono { get; set; }

    public string Essaldoinicial { get; set; } = null!;

    public int Esfija { get; set; }

    public int StatusSerie { get; set; }

    public int IdConfigcuenta { get; set; }

    public int IdArea { get; set; }

    public int IdModulo { get; set; }

    public int IdTipoPoliza { get; set; }

    public int IdFuncionmodulo { get; set; }

    public virtual ICollection<ContPolizaSeriesdet> ContPolizaSeriesdets { get; set; } = new List<ContPolizaSeriesdet>();

    public virtual ICollection<ContPoliza> ContPolizas { get; set; } = new List<ContPoliza>();

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual ContModFuncione IdFuncionmoduloNavigation { get; set; } = null!;

    public virtual ContModulo IdModuloNavigation { get; set; } = null!;

    public virtual ContTipoPoliza IdTipoPolizaNavigation { get; set; } = null!;
}
