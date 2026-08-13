using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AlmacenRegEvalProveedorDet
{
    public int IdRegistroDet { get; set; }

    public int IdRegistro { get; set; }

    public int IdTipo { get; set; }

    public int IdEvaluacion { get; set; }

    public string DescEvaluacion { get; set; } = null!;

    public int Secuencia { get; set; }

    public int? Ponderacion { get; set; }

    public int? OpcionValue { get; set; }

    public int? IdAccion { get; set; }

    public string? DescAccion { get; set; }

    public int? IdAreaDepto { get; set; }

    public int? IdDepto { get; set; }

    public string? Observaciones { get; set; }

    public virtual CatAlmacenAccionesSeg? IdAccionNavigation { get; set; }

    public virtual CatAlmacenEvaluacionProveedore IdEvaluacionNavigation { get; set; } = null!;

    public virtual AlmacenRegEvalProveedor IdRegistroNavigation { get; set; } = null!;

    public virtual CatAlmacenTipoEvaluacion IdTipoNavigation { get; set; } = null!;
}
