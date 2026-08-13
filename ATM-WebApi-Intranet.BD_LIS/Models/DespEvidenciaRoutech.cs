using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespEvidenciaRoutech
{
    public int IdEvidenciaRoutech { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<DespTipoevidenciaDetalle> DespTipoevidenciaDetalles { get; set; } = new List<DespTipoevidenciaDetalle>();
}
