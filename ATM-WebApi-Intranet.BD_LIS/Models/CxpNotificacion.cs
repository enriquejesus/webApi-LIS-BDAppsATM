using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpNotificacion
{
    public int IdNotificacion { get; set; }

    public DateTime Fecha { get; set; }

    public int IdTipo { get; set; }

    public int Estatus { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Mensaje { get; set; }

    public string? Destinatario { get; set; }

    public virtual ICollection<CxpNotificacionDestinatario> CxpNotificacionDestinatarios { get; set; } = new List<CxpNotificacionDestinatario>();

    public virtual CxpTipoNotificacion IdTipoNavigation { get; set; } = null!;
}
