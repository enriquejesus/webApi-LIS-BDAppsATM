using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpTipoEvaluacionProv
{
    public int IdTipo { get; set; }

    public string? Descripcion { get; set; }

    public int Orden { get; set; }

    public string? Estatus { get; set; }

    public virtual ICollection<CxpRegistroEvalProveedorDet> CxpRegistroEvalProveedorDets { get; set; } = new List<CxpRegistroEvalProveedorDet>();

    public virtual ICollection<CxpTipoEvaluacionProvDet> CxpTipoEvaluacionProvDets { get; set; } = new List<CxpTipoEvaluacionProvDet>();
}
