using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigReportesGrupo
{
    public int IdGrupo { get; set; }

    public string NombreGrupo { get; set; } = null!;

    public int IdTitulo { get; set; }

    public string NivelDesglose { get; set; } = null!;

    public string OperacionAritmetica { get; set; } = null!;

    public virtual ICollection<ContConfigReportesGruposDet> ContConfigReportesGruposDets { get; set; } = new List<ContConfigReportesGruposDet>();

    public virtual ContConfigReportesTitulo IdTituloNavigation { get; set; } = null!;
}
