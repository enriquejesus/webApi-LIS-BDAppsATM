using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoBitacoraareadepto
{
    public string IdUnidad { get; set; } = null!;

    public int Renglon { get; set; }

    public DateTime? Fecha { get; set; }

    public int? EdoDoc { get; set; }

    public int? IdAreaunidadant { get; set; }

    public int? IdDeptounidadant { get; set; }

    public int? IdAreaunidadnvo { get; set; }

    public int? IdDeptounidadnvo { get; set; }

    public string? IdIngreso { get; set; }

    public int? IdAutorizo { get; set; }

    public string? Observaciones { get; set; }

    public int? StatusUnidad { get; set; }

    public int? IdMultiEmpresaAnt { get; set; }

    public int? IdMultiEmpresaNvo { get; set; }

    public int? IdTipoOperacionAnt { get; set; }

    public int? IdTipoOperacionNvo { get; set; }

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;
}
