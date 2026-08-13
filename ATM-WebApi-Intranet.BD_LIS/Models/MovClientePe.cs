using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MovClientePe
{
    public DateTime FechaGuia { get; set; }

    public string NumGuia { get; set; } = null!;

    public string? NoCarta { get; set; }

    public string? ObservacionesGuia { get; set; }

    public string? NumGuiaAsignado { get; set; }

    public string Origen { get; set; } = null!;

    public string Destino { get; set; } = null!;

    public string Remintente { get; set; } = null!;

    public string Cliente { get; set; } = null!;

    public string Destinatario { get; set; } = null!;

    public string? Terceria { get; set; }

    public string? Remisionado { get; set; }

    public string? Entregado { get; set; }

    public string StatusGuia { get; set; } = null!;

    public int NoViaje { get; set; }

    public int IdArea { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? Operador { get; set; }

    public string? NoRemision { get; set; }

    public int Consecutivo { get; set; }

    public string? DescripcionProducto { get; set; }

    public int? Semana { get; set; }

    public int NoGuia { get; set; }

    public string? IdIngreso { get; set; }
}
