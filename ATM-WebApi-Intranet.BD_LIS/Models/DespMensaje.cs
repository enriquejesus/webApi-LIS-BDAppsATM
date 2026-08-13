using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespMensaje
{
    public int IdArea { get; set; }

    public int IdMensaje { get; set; }

    public string? Mensaje { get; set; }

    public int? Status { get; set; }

    public int? Referencia { get; set; }

    public int? Zipcode { get; set; }

    public int? Viaje { get; set; }

    public int? IdAreaViaje { get; set; }

    public int? IdViaje { get; set; }

    public int? IdPedido { get; set; }

    public int Desttype { get; set; }

    public DateTime? Recvdate { get; set; }

    public DateTime? Msgdate { get; set; }

    public DateTime? Posdate { get; set; }

    public int? Prioridad { get; set; }

    public string? Mctnumber { get; set; }

    public string? IdUnidad { get; set; }

    public string? Mctname { get; set; }

    public string? Posicion { get; set; }

    public decimal? Poslat { get; set; }

    public decimal? Poslon { get; set; }

    public string? Qtype { get; set; }

    public string? Retfile { get; set; }

    public string? IdDespachador { get; set; }

    public string? StatusQt { get; set; }

    public string? Tipo { get; set; }

    public string? Timezone { get; set; }

    public string? Ignition { get; set; }

    public string? Acuserecibo { get; set; }

    public string? StatusCs { get; set; }

    public int IdMacro { get; set; }

    public int IdPedidopk { get; set; }

    public int? IdLocalizador { get; set; }

    public virtual ICollection<TlocalMensajeMovimiento> TlocalMensajeMovimientos { get; set; } = new List<TlocalMensajeMovimiento>();
}
