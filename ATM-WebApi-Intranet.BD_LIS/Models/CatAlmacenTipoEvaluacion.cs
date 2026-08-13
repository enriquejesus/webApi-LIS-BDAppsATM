using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CatAlmacenTipoEvaluacion
{
    public int IdTipo { get; set; }

    public string? Descripcion { get; set; }

    public int Orden { get; set; }

    public string Estatus { get; set; } = null!;

    public virtual ICollection<AlmacenRegEvalProveedorDet> AlmacenRegEvalProveedorDets { get; set; } = new List<AlmacenRegEvalProveedorDet>();

    public virtual ICollection<CatAlmacenEvaluacionProveedore> CatAlmacenEvaluacionProveedores { get; set; } = new List<CatAlmacenEvaluacionProveedore>();
}
