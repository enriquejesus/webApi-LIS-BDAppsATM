using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidointerfase
{
    public int IdArea { get; set; }

    public string NumPedido { get; set; } = null!;

    public string SistOrigen { get; set; } = null!;

    public int? IdCliente { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdRemitente { get; set; }

    public int? IdDestino { get; set; }

    public int? IdDestinatario { get; set; }

    public int? IdFraccion { get; set; }

    public int? IdProducto { get; set; }

    public DateTime? FPedido { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? IdContenedor1b { get; set; }

    public int Status { get; set; }

    public string NumViajeorigen { get; set; } = null!;

    public DateTime? FCariniReal { get; set; }

    public int? IdRuta { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FCarfinReal { get; set; }

    public int? IdOperador2 { get; set; }

    public DateTime? FDesiniReal { get; set; }

    public DateTime? FDesfinReal { get; set; }

    public DateTime? FCariniProg { get; set; }

    public DateTime? FCarfinProg { get; set; }

    public DateTime? FDesiniProg { get; set; }

    public DateTime? FDesfinProg { get; set; }

    public decimal? Kilos { get; set; }

    public decimal? Pies { get; set; }

    public string? NoRemision { get; set; }

    public string? RecogerEn { get; set; }

    public string? EntregarEn { get; set; }

    public string? ValorDeclarado { get; set; }

    public string? ObservacionesPedido { get; set; }

    public string? IdIngreso { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? TipoPago { get; set; }

    public string? TipoCobro { get; set; }

    public string IdContenedor1 { get; set; } = null!;

    public string? TipoServ { get; set; }

    public string? IdLinearem1 { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }
}
