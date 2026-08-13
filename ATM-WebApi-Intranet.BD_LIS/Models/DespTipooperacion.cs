using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTipooperacion
{
    public int IdTipoOperacion { get; set; }

    public string TipoOperacion { get; set; } = null!;

    public string? Segmento1 { get; set; }

    public int Clasificacion { get; set; }

    public int IdAreaTipoOperacion { get; set; }

    public string? CentroBeneficio { get; set; }

    public string? CentroCostoOp { get; set; }

    public string? TipoComision { get; set; }

    public decimal? PorcFijo { get; set; }

    public virtual ICollection<DespAsignacion> DespAsignacions { get; set; } = new List<DespAsignacion>();

    public virtual ICollection<DespCamposadicionalesEntsal> DespCamposadicionalesEntsals { get; set; } = new List<DespCamposadicionalesEntsal>();

    public virtual ICollection<DespPedidoconsconfig> DespPedidoconsconfigs { get; set; } = new List<DespPedidoconsconfig>();

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespRegistroEntsal> DespRegistroEntsals { get; set; } = new List<DespRegistroEntsal>();

    public virtual ICollection<DespSeguimientoAsignacion> DespSeguimientoAsignacions { get; set; } = new List<DespSeguimientoAsignacion>();

    public virtual ICollection<DespSeguimiento> DespSeguimientos { get; set; } = new List<DespSeguimiento>();

    public virtual ICollection<DespTipooperacionAdicionale> DespTipooperacionAdicionales { get; set; } = new List<DespTipooperacionAdicionale>();

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();

    public virtual ICollection<TraficoConvenio> TraficoConvenios { get; set; } = new List<TraficoConvenio>();

    public virtual ICollection<TraficoLiquidacion> TraficoLiquidacions { get; set; } = new List<TraficoLiquidacion>();
}
