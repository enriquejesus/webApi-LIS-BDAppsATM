using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRentada
{
    public int IdRenta { get; set; }

    public int? NoViaje { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdDolly { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public int? IdOperador { get; set; }

    public string? IDCliente { get; set; }

    public int? IdRemitente { get; set; }

    public int? IdDestinatario { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdDestino { get; set; }

    public int? IdFraccion { get; set; }

    public string? NumGuia { get; set; }

    public string? Remision { get; set; }

    public DateTime? FechaEntrega { get; set; }

    public int? PesoCarga { get; set; }

    public int? PesoDescarga { get; set; }

    public int? Terceria { get; set; }

    public DateTime? FechaCargaIni { get; set; }

    public DateTime? FechaCargaFin { get; set; }

    public DateTime? FechaDesIni { get; set; }

    public DateTime? FechaDesFin { get; set; }

    public string? NoConfor { get; set; }

    public string? Observaciones { get; set; }

    public int? Flete { get; set; }

    public int? Autopistas { get; set; }

    public int? IvaGuia { get; set; }

    public int? Monto { get; set; }
}
