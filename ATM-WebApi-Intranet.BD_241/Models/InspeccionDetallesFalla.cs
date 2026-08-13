using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_241.Models;

public partial class InspeccionDetallesFalla
{
    public int IdDetalleFalla { get; set; }

    public int IdInspeccion { get; set; }

    public string TipoFalla { get; set; } = null!;

    public string UbicacionParte { get; set; } = null!;

    public virtual InspeccionesPerimetrale IdInspeccionNavigation { get; set; } = null!;
}
