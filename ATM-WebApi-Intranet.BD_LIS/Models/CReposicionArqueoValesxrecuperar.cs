using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CReposicionArqueoValesxrecuperar
{
    public int IdArqueoValexrecuperar { get; set; }

    public string? IdValeProv { get; set; }

    public decimal? Cantidad { get; set; }

    public int? OrigenRecurso { get; set; }

    public int? IdCaja { get; set; }

    public int? IdPolizaArqueo { get; set; }

    public bool Estatus { get; set; }
}
