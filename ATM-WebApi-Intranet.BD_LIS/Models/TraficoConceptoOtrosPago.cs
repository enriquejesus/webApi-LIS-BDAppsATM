using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConceptoOtrosPago
{
    public int IdOtrosPagos { get; set; }

    public string ClaveOtrosPagos { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string Estatus { get; set; } = null!;

    public int FormaPagoNom { get; set; }
}
