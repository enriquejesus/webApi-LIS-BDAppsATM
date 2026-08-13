using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpTipoNotificacion
{
    public int IdTipo { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public virtual ICollection<CxpNotificacion> CxpNotificacions { get; set; } = new List<CxpNotificacion>();
}
