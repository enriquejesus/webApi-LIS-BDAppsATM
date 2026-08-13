using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigReportesTitulo
{
    public int IdTitulo { get; set; }

    public string NombreTitulo { get; set; } = null!;

    public int IdReporte { get; set; }

    public virtual ICollection<ContConfigReportesGrupo> ContConfigReportesGrupos { get; set; } = new List<ContConfigReportesGrupo>();

    public virtual ContConfigReporte IdReporteNavigation { get; set; } = null!;
}
