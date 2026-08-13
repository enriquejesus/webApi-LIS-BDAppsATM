using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatObjetoImpuesto
{
    public int IdObjetoImpuesto { get; set; }

    public string ClaveObjetoImpuesto { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public virtual ICollection<GeneralIva> GeneralIvas { get; set; } = new List<GeneralIva>();

    public virtual ICollection<TraficoFactOtro> TraficoFactOtros { get; set; } = new List<TraficoFactOtro>();

    public virtual ICollection<TraficoGuiaAdicionale> TraficoGuiaAdicionales { get; set; } = new List<TraficoGuiaAdicionale>();
}
