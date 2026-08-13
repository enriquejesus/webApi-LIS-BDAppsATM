using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralProcesoEnvioemail
{
    public int TipoProceso { get; set; }

    public string NombreProceso { get; set; } = null!;

    public string DescripcionProceso { get; set; } = null!;

    public virtual ICollection<GeneralEmailGrupoenvio> GeneralEmailGrupoenvios { get; set; } = new List<GeneralEmailGrupoenvio>();
}
