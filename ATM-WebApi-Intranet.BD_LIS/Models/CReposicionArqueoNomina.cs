using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CReposicionArqueoNomina
{
    public int IdReposicionNomina { get; set; }

    public int IdReposicion { get; set; }

    public int IdRenReposicion { get; set; }

    public int? IdCaja { get; set; }

    public int IdPersonal { get; set; }

    public decimal Cantidad { get; set; }

    public DateTime FechaIngreso { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public bool Procesado { get; set; }

    public DateTime? FechaProcesado { get; set; }

    public virtual CReposicionDoc CReposicionDoc { get; set; } = null!;
}
