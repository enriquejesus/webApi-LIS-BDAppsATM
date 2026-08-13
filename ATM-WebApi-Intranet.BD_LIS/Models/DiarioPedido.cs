using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DiarioPedido
{
    public int IdPedidopk { get; set; }

    public string? DescripcionProducto { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public DateTime? FPedido { get; set; }

    public DateTime? FCariniProg { get; set; }

    public DateTime? FDesiniProg { get; set; }

    public string? Cliente { get; set; }

    public string? Remitente { get; set; }

    public string? Destinatario { get; set; }
}
