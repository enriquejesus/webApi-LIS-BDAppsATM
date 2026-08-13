using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpDesgloseMe
{
    public int? IdConcepto { get; set; }

    public int? Renglon { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int? Consecutivo { get; set; }

    public int? IdArea { get; set; }

    public decimal? Monto { get; set; }

    public int? NoGuia { get; set; }

    public int? IdAreaGuia { get; set; }

    public int? IdConceptoFact { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public bool? Excluido { get; set; }
}
