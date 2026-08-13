using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConceptoDeduccion
{
    public int IdDeduccion { get; set; }

    public string ClaveSat { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string? Comentario { get; set; }

    public string Estatus { get; set; } = null!;

    public int FormaPagoNom { get; set; }
}
