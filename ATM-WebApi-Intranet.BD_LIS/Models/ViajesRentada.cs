using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ViajesRentada
{
    public DateTime? FechaEntrega { get; set; }

    public string? IDCliente { get; set; }

    public int? NoViaje { get; set; }

    public int? Flete { get; set; }

    public int? Autopistas { get; set; }

    public int? IvaGuia { get; set; }

    public string? NumGuia { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdUnidad { get; set; }

    public string? Remision { get; set; }

    public string? IdRemolque2 { get; set; }

    public string PersonalNombre { get; set; } = null!;

    public string Cliente { get; set; } = null!;

    public string PlazaDestino { get; set; } = null!;

    public string? PlazaOrigen { get; set; }

    public string DescProducto { get; set; } = null!;

    public string ClienteDestinatario { get; set; } = null!;

    public int? Peso { get; set; }

    public int? Monto { get; set; }
}
