using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoOperacionSueldoDet
{
    public int IdOperacion { get; set; }

    public int NoEjes { get; set; }

    public int Consecutivo { get; set; }

    public decimal KmsLimiteInferior { get; set; }

    public decimal KmsLimiteSuperior { get; set; }

    public decimal CuotaBaja { get; set; }

    public decimal CuotaAlta { get; set; }
}
