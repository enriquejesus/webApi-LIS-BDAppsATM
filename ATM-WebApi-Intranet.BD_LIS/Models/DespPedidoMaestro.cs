using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoMaestro
{
    public int IdPedidoMaestro { get; set; }

    public int IdTipoServicio { get; set; }

    public int Estatus { get; set; }

    public int IdOrigen { get; set; }

    public int IdDestino { get; set; }

    public string? EstatusSeg { get; set; }

    public string? OrigenTramo { get; set; }

    public string? DestinoTramo { get; set; }

    public string IdIngreso { get; set; } = null!;

    public string? IdModifico { get; set; }

    public DateTime FechaIngreso { get; set; }

    public DateTime? FechaModifico { get; set; }

    public virtual ICollection<DespPedidoMaestroSeg> DespPedidoMaestroSegs { get; set; } = new List<DespPedidoMaestroSeg>();

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicituds { get; set; } = new List<TlocalSolicitud>();
}
