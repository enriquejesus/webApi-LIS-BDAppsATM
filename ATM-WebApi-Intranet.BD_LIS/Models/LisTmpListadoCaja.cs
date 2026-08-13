using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LisTmpListadoCaja
{
    public short Spid { get; set; }

    public int IdDb { get; set; }

    public DateTime FechaRegistro { get; set; }

    public string? Proceso { get; set; }

    public int IdEmpresa { get; set; }

    public int IdArea { get; set; }

    public int IdCaja { get; set; }

    public string Caja { get; set; } = null!;
}
