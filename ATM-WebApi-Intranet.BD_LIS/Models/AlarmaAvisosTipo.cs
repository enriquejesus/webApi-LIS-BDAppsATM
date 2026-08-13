using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AlarmaAvisosTipo
{
    public int IdTipo { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public virtual ICollection<AlarmaAviso> AlarmaAvisos { get; set; } = new List<AlarmaAviso>();

    public virtual EstatusCatalogo EstatusNavigation { get; set; } = null!;
}
