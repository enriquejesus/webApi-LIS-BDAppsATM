using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AlarmaUsuario
{
    public int IdAlarmaUsuario { get; set; }

    public int IdAlarma { get; set; }

    public string IdUsuario { get; set; } = null!;

    public virtual ICollection<AlarmaDetalle> AlarmaDetalles { get; set; } = new List<AlarmaDetalle>();

    public virtual Alarma IdAlarmaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
