using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmValero
{
    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public DateTime? FechaRealViaje { get; set; }

    public string NumGuia { get; set; } = null!;

    public string? NumGuiaAsignado { get; set; }

    public int IdCliente { get; set; }

    public string Cliente { get; set; } = null!;

    public int IdRemitente { get; set; }

    public string Remitente { get; set; } = null!;

    public int IdDestinatario { get; set; }

    public string Destinatario { get; set; } = null!;

    public string StatusGuia { get; set; } = null!;
}
