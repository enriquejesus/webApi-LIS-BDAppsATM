using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTiposegdetAccion
{
    public string Descripcion { get; set; } = null!;

    public int IdAccion { get; set; }

    public string Opcion { get; set; } = null!;

    public int IdTipoSeg { get; set; }

    public int IdStatusviaje { get; set; }

    public virtual DespTiposegdet DespTiposegdet { get; set; } = null!;

    public virtual DespAccionesCatalogo IdAccionNavigation { get; set; } = null!;
}
