using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralEmailGrupoenvio
{
    public int IdGrupo { get; set; }

    public string NombreGrupo { get; set; } = null!;

    public int IdCliente { get; set; }

    public int TipoProceso { get; set; }

    public string GrupoenvioTo { get; set; } = null!;

    public string GrupoenvioCc { get; set; } = null!;

    public string GrupoenvioBcc { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual GeneralProcesoEnvioemail TipoProcesoNavigation { get; set; } = null!;
}
