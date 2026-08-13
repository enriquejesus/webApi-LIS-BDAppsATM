using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigReporte
{
    public int IdReporte { get; set; }

    public string NombreReporte { get; set; } = null!;

    public string? DescripcionReporte { get; set; }

    public int IdEmpresa { get; set; }

    public int IdTipoCont { get; set; }

    public string VisibilidadReporte { get; set; } = null!;

    public string EstatusReporte { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime? FechaIngreso { get; set; }

    public virtual ICollection<ContConfigReportesTitulo> ContConfigReportesTitulos { get; set; } = new List<ContConfigReportesTitulo>();

    public virtual Empresa IdEmpresaNavigation { get; set; } = null!;

    public virtual ContTipoContabilidad IdTipoContNavigation { get; set; } = null!;
}
