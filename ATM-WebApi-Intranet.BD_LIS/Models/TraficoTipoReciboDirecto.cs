using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoTipoReciboDirecto
{
    public int IdTipoRecibo { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<TraficoLiquidacionDirectum> TraficoLiquidacionDirecta { get; set; } = new List<TraficoLiquidacionDirectum>();
}
