using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpTipoEvaluacionProvDet
{
    public int IdEvaluacion { get; set; }

    public string? Descripcion { get; set; }

    public int IdTipo { get; set; }

    public decimal Puntaje { get; set; }

    public string Estatus { get; set; } = null!;

    public int Orden { get; set; }

    public virtual ICollection<CxpRegistroEvalProveedorDet> CxpRegistroEvalProveedorDets { get; set; } = new List<CxpRegistroEvalProveedorDet>();

    public virtual CxpTipoEvaluacionProv IdTipoNavigation { get; set; } = null!;
}
