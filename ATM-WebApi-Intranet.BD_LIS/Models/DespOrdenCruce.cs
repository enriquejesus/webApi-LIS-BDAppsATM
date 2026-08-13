using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespOrdenCruce
{
    public int IdArea { get; set; }

    public int IdOrden { get; set; }

    public DateTime Fecha { get; set; }

    public string? IdLinearem { get; set; }

    public string? IdRemolque { get; set; }

    public int TipoViaje { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdDestino { get; set; }

    public int? IdCliente { get; set; }

    public string? IdLineatr { get; set; }

    public string? IdTractor { get; set; }

    public int? IdOperador { get; set; }

    public string StatusRem { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public int? IdAutorizo { get; set; }

    public string? Observaciones { get; set; }

    public string? NombreOp { get; set; }

    public int? IdStatusRem { get; set; }

    public int? NoViaje { get; set; }

    public virtual TraficoViaje? TraficoViaje { get; set; }
}
