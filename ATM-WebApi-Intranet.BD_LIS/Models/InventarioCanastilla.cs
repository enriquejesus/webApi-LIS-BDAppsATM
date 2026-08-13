using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioCanastilla
{
    public int IdCanastilla { get; set; }

    public int? IdSolicitud { get; set; }

    public string EstatusCanastilla { get; set; } = null!;

    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public string IdUsuario { get; set; } = null!;

    public virtual MttoSolicitud? IdSolicitudNavigation { get; set; }
}
