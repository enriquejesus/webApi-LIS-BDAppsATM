using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Estado
{
    public int IdEstado { get; set; }

    public int IdPais { get; set; }

    public string Nombre { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public virtual EstatusCatalogo EstatusNavigation { get; set; } = null!;

    public virtual Pai IdPaisNavigation { get; set; } = null!;
}
