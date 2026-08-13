using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatTipoExportacion
{
    public int IdTipoExportacion { get; set; }

    public string ClaveTipoExportacion { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();

    public virtual ICollection<TraficoConvenio> TraficoConvenios { get; set; } = new List<TraficoConvenio>();

    public virtual ICollection<TraficoGuiaAdicionale> TraficoGuiaAdicionales { get; set; } = new List<TraficoGuiaAdicionale>();
}
