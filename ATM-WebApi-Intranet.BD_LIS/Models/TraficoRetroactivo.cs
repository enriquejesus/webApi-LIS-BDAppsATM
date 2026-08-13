using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRetroactivo
{
    public int IdRetroactivo { get; set; }

    public int IdArea { get; set; }

    public int IdPlazaemision { get; set; }

    public int IdRuta { get; set; }

    public int IdRemitente { get; set; }

    public int IdDestinatario { get; set; }

    public int IdCliente { get; set; }

    public int TarifaPorcentaje { get; set; }

    public decimal MontoTarifa { get; set; }

    public decimal MontoPorcentaje { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public DateTime? FechaElaboracion { get; set; }

    public string? TipoCobro { get; set; }

    public int IdFraccion { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual TraficoCliente IdDestinatarioNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaemisionNavigation { get; set; } = null!;

    public virtual TraficoCliente IdRemitenteNavigation { get; set; } = null!;

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual ICollection<TraficoRetroactivoDet> TraficoRetroactivoDets { get; set; } = new List<TraficoRetroactivoDet>();
}
