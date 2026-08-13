using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoDemora
{
    public int IdDemora { get; set; }

    public int? IdPedido { get; set; }

    public string? Shipment { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? IdProducto { get; set; }

    public string? IdCliente { get; set; }

    public string? Origen { get; set; }

    public string? Destino { get; set; }

    public DateTime? Fllegada { get; set; }

    public DateTime? Fsalida { get; set; }

    public decimal? Dias { get; set; }

    public decimal? Costo { get; set; }

    public string? Facturado { get; set; }
}
