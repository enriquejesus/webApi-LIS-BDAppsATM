using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPosicionUnidad
{
    public int IdPosicion { get; set; }

    public string IdUnidad { get; set; } = null!;

    public DateTime Posdate { get; set; }

    public string? Mctnumber { get; set; }

    public string? Mctname { get; set; }

    public int? IdArea { get; set; }

    public string? Posicion { get; set; }

    public int? Zipcode { get; set; }

    public decimal? Poslat { get; set; }

    public decimal? Poslon { get; set; }

    public string? Timezone { get; set; }

    public string? Ignition { get; set; }

    public int? IdStatus { get; set; }

    public int? IdAreaViaje { get; set; }

    public int? IdViaje { get; set; }

    public int? IdPedido { get; set; }

    public int IdPedidopk { get; set; }

    public int Velocidad { get; set; }

    public int Angulo { get; set; }

    public string Direccion { get; set; } = null!;

    public DateTime? Fechaeta { get; set; }

    public int DistFaltante { get; set; }
}
