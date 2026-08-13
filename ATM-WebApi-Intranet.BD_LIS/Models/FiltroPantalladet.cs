using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FiltroPantalladet
{
    public int IdFiltrodet { get; set; }

    public int IdFiltro { get; set; }

    public int TipoFiltro { get; set; }

    public string IdCampo { get; set; } = null!;

    public string DescCampo { get; set; } = null!;

    public string NombreControl { get; set; } = null!;

    public virtual FiltroPantalla IdFiltroNavigation { get; set; } = null!;
}
