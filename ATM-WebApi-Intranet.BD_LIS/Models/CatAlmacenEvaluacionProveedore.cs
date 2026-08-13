using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CatAlmacenEvaluacionProveedore
{
    public int IdEvaluacion { get; set; }

    public string? Descripcion { get; set; }

    public int IdTipo { get; set; }

    public int Ponderacion { get; set; }

    public string Estatus { get; set; } = null!;

    public int Orden { get; set; }

    public virtual ICollection<AlmacenRegEvalProveedorDet> AlmacenRegEvalProveedorDets { get; set; } = new List<AlmacenRegEvalProveedorDet>();

    public virtual CatAlmacenTipoEvaluacion IdTipoNavigation { get; set; } = null!;
}
