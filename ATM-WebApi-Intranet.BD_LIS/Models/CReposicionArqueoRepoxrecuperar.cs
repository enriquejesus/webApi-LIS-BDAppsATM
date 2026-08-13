using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CReposicionArqueoRepoxrecuperar
{
    public int IdArqueoXrecuperar { get; set; }

    public string? IdPoliza { get; set; }

    public decimal? MontoPoliza { get; set; }

    public int? OrigenRecurso { get; set; }

    public int? IdCaja { get; set; }

    public int? IdPolizaArqueo { get; set; }

    public bool Estatus { get; set; }
}
