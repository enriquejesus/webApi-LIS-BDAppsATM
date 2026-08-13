using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCartaCobro
{
    public string NoCarta { get; set; } = null!;

    public int IdArea { get; set; }

    public int? IdTipoMoneda { get; set; }

    public DateTime? FechaCarta { get; set; }

    public int IdCliente { get; set; }

    public decimal MontoCarta { get; set; }

    public decimal MontoPagoCarta { get; set; }

    public DateTime? FechaPago { get; set; }

    public string? Original { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string Estatus { get; set; } = null!;

    public int IdEstatus { get; set; }

    public int Automatica { get; set; }

    public DateOnly? FechaAceptacion { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum? IdTipoMonedaNavigation { get; set; }

    public virtual ICollection<TraficoGuium> TraficoGuia { get; set; } = new List<TraficoGuium>();
}
