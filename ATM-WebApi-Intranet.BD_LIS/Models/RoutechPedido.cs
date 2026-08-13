using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RoutechPedido
{
    public int IdRoutechOp { get; set; }

    public int IdEmpresaRoutech { get; set; }

    public int? IdPersonal { get; set; }

    public string? IdUnidad { get; set; }

    public int? IdRuta { get; set; }

    public string? NoViaje { get; set; }

    public int? IdPedido { get; set; }

    public int? IdCliente { get; set; }

    public bool? Estatus { get; set; }

    public bool? Procesado { get; set; }

    public int? ViajeRoutech { get; set; }

    public int? IdSesion { get; set; }

    public bool? Finalizado { get; set; }

    public virtual Cliente? IdClienteNavigation { get; set; }

    public virtual DespPedido? IdPedidoNavigation { get; set; }

    public virtual PersonalPersonal? IdPersonalNavigation { get; set; }

    public virtual TraficoRutum? IdRutaNavigation { get; set; }

    public virtual MttoUnidade? IdUnidadNavigation { get; set; }
}
