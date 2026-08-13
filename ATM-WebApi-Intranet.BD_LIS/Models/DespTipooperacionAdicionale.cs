using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTipooperacionAdicionale
{
    public int IdTipoOperacion { get; set; }

    public int Consecutivo { get; set; }

    public string NombreCampo { get; set; } = null!;

    public string Titulo { get; set; } = null!;

    public string Formato { get; set; } = null!;

    public string? ValidarCampo { get; set; }

    public virtual DespTipooperacion IdTipoOperacionNavigation { get; set; } = null!;
}
