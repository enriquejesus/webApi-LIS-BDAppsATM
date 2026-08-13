using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRdiarioVigilancium
{
    public int IdRdiario { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? IdDolly { get; set; }

    public string? LoV { get; set; }

    public bool? Extintor { get; set; }

    public bool? Refaccion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? Fecha { get; set; }

    public string? EoS { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdDestino { get; set; }

    public string? Observaciones { get; set; }
}
