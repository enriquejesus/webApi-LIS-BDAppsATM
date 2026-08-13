using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CatAlmacenAccionesSeg
{
    public int IdAccion { get; set; }

    public string DescAccion { get; set; } = null!;

    public string? Estatus { get; set; }

    public virtual ICollection<AlmacenRegEvalProveedorDet> AlmacenRegEvalProveedorDets { get; set; } = new List<AlmacenRegEvalProveedorDet>();

    public virtual ICollection<CxpRegistroEvalProveedorDet> CxpRegistroEvalProveedorDets { get; set; } = new List<CxpRegistroEvalProveedorDet>();
}
