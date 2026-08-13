using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Unidadposicione
{
    public string IdUnidad { get; set; } = null!;

    public DateTime Posdate { get; set; }

    public string? Mctnumber { get; set; }

    public string? Mctname { get; set; }

    public int? IdArea { get; set; }

    public string? Posicion { get; set; }

    public int? Zipcode { get; set; }

    public string? Poslat { get; set; }

    public string? Poslon { get; set; }

    public string? Timezone { get; set; }

    public string? Ignition { get; set; }

    public int? IdStatus { get; set; }

    public int? IdAreaViaje { get; set; }

    public int? IdViaje { get; set; }

    public int? IdPedido { get; set; }

    public DateTime Expr1 { get; set; }
}
