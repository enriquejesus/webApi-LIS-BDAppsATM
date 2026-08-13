using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LisTmpListadoEmpresa
{
    public short Spid { get; set; }

    public int IdDb { get; set; }

    public DateTime FechaRegistro { get; set; }

    public string Proceso { get; set; } = null!;

    public int IdEmpresa { get; set; }

    public string Empresa { get; set; } = null!;

    public int IdConfigcuenta { get; set; }
}
