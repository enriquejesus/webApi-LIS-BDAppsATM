using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Webcliente
{
    public int IdCliente { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? Personalnombre { get; set; }

    public string Origen { get; set; } = null!;

    public string Destinatario { get; set; } = null!;

    public string Destino { get; set; } = null!;

    public string DescProducto { get; set; } = null!;

    public int IdProducto { get; set; }

    public string NumGuia { get; set; } = null!;

    public string? NoRemision { get; set; }

    public DateTime? FDesiniProg { get; set; }

    public decimal? Peso { get; set; }

    public int? Consecutivo { get; set; }

    public DateTime? FCariniReal { get; set; }

    public DateTime? FCarfinReal { get; set; }

    public DateTime? FDesiniReal { get; set; }

    public DateTime? FDesfinReal { get; set; }

    public string StatusGuia { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? PrNombre { get; set; }

    public int? IdPedido { get; set; }

    public int NoViaje { get; set; }

    public string? Posicion { get; set; }

    public DateTime? Posdate { get; set; }

    public string? Campo2 { get; set; }

    public int? IdOperador { get; set; }

    public int IdArea { get; set; }

    public int? Expr1 { get; set; }

    public int? Expr2 { get; set; }

    public int? Expr3 { get; set; }
}
