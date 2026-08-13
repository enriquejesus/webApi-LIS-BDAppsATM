using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespEvidenciaDetalle
{
    public int IdEvidenciaDetalle { get; set; }

    public int IdEvidencia { get; set; }

    public int IdTipoevidenciaDetalle { get; set; }

    public int Completo { get; set; }

    public string Referencia { get; set; } = null!;

    public virtual DespEvidencium IdEvidenciaNavigation { get; set; } = null!;

    public virtual DespTipoevidenciaDetalle IdTipoevidenciaDetalleNavigation { get; set; } = null!;
}
