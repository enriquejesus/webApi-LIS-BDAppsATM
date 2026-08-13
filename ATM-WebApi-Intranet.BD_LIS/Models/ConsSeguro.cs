using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsSeguro
{
    public int IdSeguro { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal Factortarifaseguro { get; set; }

    public string? Aseguradora { get; set; }

    public string NumPoliza { get; set; } = null!;

    public DateTime FechaVencimiento { get; set; }

    public string Leyenda { get; set; } = null!;

    public int TipoSeguro { get; set; }

    public int IdOtro { get; set; }

    public virtual ICollection<ConsFactura> ConsFacturas { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsSolicitud> ConsSolicituds { get; set; } = new List<ConsSolicitud>();

    public virtual TraficoFactOtro IdOtroNavigation { get; set; } = null!;

    public virtual ICollection<TraficoCliente> TraficoClientes { get; set; } = new List<TraficoCliente>();

    public virtual ICollection<TraficoGuium> TraficoGuia { get; set; } = new List<TraficoGuium>();
}
