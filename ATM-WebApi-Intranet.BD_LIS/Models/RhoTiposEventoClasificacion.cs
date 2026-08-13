using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoTiposEventoClasificacion
{
    public int IdClasificacionEvento { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public virtual ICollection<RhoTipoEvento> RhoTipoEventos { get; set; } = new List<RhoTipoEvento>();
}
