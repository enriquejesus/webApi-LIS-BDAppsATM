using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTipoevidenciaDetalle
{
    public int IdTipoevidenciaDetalle { get; set; }

    public int IdTipoevidencia { get; set; }

    public string Titulo { get; set; } = null!;

    public int? IdEvidenciaRoutech { get; set; }

    public virtual ICollection<DespEvidenciaDetalle> DespEvidenciaDetalles { get; set; } = new List<DespEvidenciaDetalle>();

    public virtual DespEvidenciaRoutech? IdEvidenciaRoutechNavigation { get; set; }

    public virtual DespTipoevidencium IdTipoevidenciaNavigation { get; set; } = null!;
}
