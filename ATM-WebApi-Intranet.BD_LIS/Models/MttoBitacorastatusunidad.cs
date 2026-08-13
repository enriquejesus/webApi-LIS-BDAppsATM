using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoBitacorastatusunidad
{
    public string IdUnidad { get; set; } = null!;

    public int Renglon { get; set; }

    public DateTime? Fecha { get; set; }

    public int? EdoDoc { get; set; }

    public int? IdCausa { get; set; }

    public int? StatusUnidadnvo { get; set; }

    public string? Observaciones { get; set; }

    public int? StatusUnidadant { get; set; }

    public string? IdIngreso { get; set; }

    public int? IdAutorizo { get; set; }

    public int? IdAreaunidad { get; set; }

    public int? IdDeptounidad { get; set; }

    public int? IdMultiEmpresaUnidad { get; set; }

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;
}
