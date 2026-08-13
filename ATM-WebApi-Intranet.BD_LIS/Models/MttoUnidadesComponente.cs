using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoUnidadesComponente
{
    public string IdUnidad { get; set; } = null!;

    public int IdComponente { get; set; }

    public string? IdInsumo { get; set; }

    public int? IdProveedor { get; set; }

    public int? KmsEstimado { get; set; }

    public int? TpoEstimado { get; set; }

    public string? TpoMedicion { get; set; }

    public DateTime? FInstalacion { get; set; }

    public DateTime? FRetiro { get; set; }

    public int? KmsInstalacion { get; set; }

    public int? KmsRetiro { get; set; }

    public int? IdArea { get; set; }

    public int? IdOrden { get; set; }

    public string? Retirado { get; set; }

    public decimal HrsEstimado { get; set; }

    public decimal HrsInstalacion { get; set; }

    public decimal HrsRetiro { get; set; }
}
