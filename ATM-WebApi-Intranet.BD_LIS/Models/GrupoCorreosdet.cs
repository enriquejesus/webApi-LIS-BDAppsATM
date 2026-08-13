using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GrupoCorreosdet
{
    public int IdGrupocorreosdet { get; set; }

    public int IdGrupo { get; set; }

    public string Remitente { get; set; } = null!;

    public string Destinatario { get; set; } = null!;

    public virtual GrupoCorreo IdGrupoNavigation { get; set; } = null!;
}
