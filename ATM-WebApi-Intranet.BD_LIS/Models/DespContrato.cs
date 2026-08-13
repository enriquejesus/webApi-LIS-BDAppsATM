using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespContrato
{
    public int IdContrato { get; set; }

    public string? NumContrato { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Lugar { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdCliente { get; set; }

    public decimal TarifaInicial { get; set; }

    public decimal TarifaActual { get; set; }

    public string? DomFiscal { get; set; }

    public string? DomFactentrega { get; set; }

    public string? Representante { get; set; }

    public DateTime FechaIni { get; set; }

    public DateTime FechaFin { get; set; }

    public int? DiasFacturacion { get; set; }

    public int? PlazoPago { get; set; }

    public string? Ingreso { get; set; }

    public string? Autoriza { get; set; }

    public decimal? VolMax { get; set; }

    public decimal? VolMin { get; set; }

    public int? DuracionContrato { get; set; }

    public int? FormaPago { get; set; }

    public string? Fianza { get; set; }

    public decimal? MontoFianza { get; set; }

    public string? Referencia { get; set; }

    public string? Observaciones { get; set; }

    public decimal? Ampliacion { get; set; }

    public string UnidadMedida { get; set; } = null!;

    public virtual ICollection<DespContratoDetAlianza> DespContratoDetAlianzas { get; set; } = new List<DespContratoDetAlianza>();

    public virtual ICollection<DespContratoDet> DespContratoDets { get; set; } = new List<DespContratoDet>();

    public virtual ICollection<DespContratoPrograma> DespContratoProgramas { get; set; } = new List<DespContratoPrograma>();

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();

    public virtual ICollection<TraficoConvenio> TraficoConvenios { get; set; } = new List<TraficoConvenio>();

    public virtual ICollection<TraficoGuium> TraficoGuia { get; set; } = new List<TraficoGuium>();

    public virtual ICollection<TraficoViaje> TraficoViajes { get; set; } = new List<TraficoViaje>();
}
