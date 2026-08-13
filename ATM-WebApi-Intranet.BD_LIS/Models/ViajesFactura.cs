using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ViajesFactura
{
    public DateTime FechaGuia { get; set; }

    public int IdCliente { get; set; }

    public int NoViaje { get; set; }

    public decimal Flete { get; set; }

    public decimal Autopistas { get; set; }

    public decimal IvaGuia { get; set; }

    public string NumGuia { get; set; } = null!;

    public string? IdRemolque1 { get; set; }

    public string? IdUnidad { get; set; }

    public string? NoRemision { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? Personalnombre { get; set; }

    public string Cliente { get; set; } = null!;

    public string PlazaDestino { get; set; } = null!;

    public string PlazaOrigen { get; set; } = null!;

    public string DescProducto { get; set; } = null!;

    public string ClienteDestinatario { get; set; } = null!;

    public decimal Peso { get; set; }

    public decimal? Monto { get; set; }
}
