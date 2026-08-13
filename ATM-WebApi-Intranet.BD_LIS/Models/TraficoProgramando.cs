using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoProgramando
{
    public int IdPrograma { get; set; }

    /// <summary>
    /// Fecha en que se programa un viaje
    /// </summary>
    public DateTime? FPrograma { get; set; }

    public int? IdFlota { get; set; }

    public string? Cliente { get; set; }

    public string? Producto { get; set; }

    public string? Origen { get; set; }

    public string? Destino { get; set; }

    public DateTime? FPcarga { get; set; }

    public DateTime? FPdescarga { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public int? IdPedido { get; set; }

    public int? Prbruto { get; set; }

    public int? Prtara { get; set; }

    public int? Prneto { get; set; }

    public DateTime? FLlegadaT { get; set; }

    public int? Ptbruto { get; set; }

    public int? Pttara { get; set; }

    public int? Ptneto { get; set; }

    public int? Pcbruto { get; set; }

    public int? Pctara { get; set; }

    public int? Pcneto { get; set; }

    public int? ClienteVsRemision { get; set; }

    public int? TerceriaVsRemision { get; set; }

    public int? Tolerancia { get; set; }

    public string? Documentacion { get; set; }

    public string? ObservDoc { get; set; }

    public string? Pago { get; set; }

    public string? ObservPago { get; set; }

    public string? ObservPesp { get; set; }

    public string? Shipment { get; set; }

    public string? Pedimento { get; set; }

    public int? Ptbruto2 { get; set; }

    public int? Pttara2 { get; set; }

    public int? Ptneto2 { get; set; }

    public int? PcBruto2 { get; set; }

    public int? PcNeto2 { get; set; }

    public int? PcTara2 { get; set; }

    public int? PrBruto2 { get; set; }

    public int? PrTara2 { get; set; }

    public int? PrNeto2 { get; set; }

    public int? Tolerancia2 { get; set; }

    public int? Clientevsremision2 { get; set; }

    public int? Terceriavsremision2 { get; set; }
}
