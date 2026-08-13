using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContFechasPolizaFija
{
    public int IdPoliza { get; set; }

    public int Renglon { get; set; }

    public DateTime? FechaAplicacion { get; set; }

    public DateTime? Anio { get; set; }

    public int? Estatus { get; set; }

    public string? PolizaReceptora { get; set; }

    public int? IdPolizaReceptora { get; set; }
}
