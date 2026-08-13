using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoTiempoActividade
{
    public int IdUnico { get; set; }

    public int IdDetalleOrden { get; set; }

    public int IdPersonal { get; set; }

    public DateTime Fechainicio { get; set; }

    public DateTime? Fechafin { get; set; }

    public string? EstatusIni { get; set; }

    public string? EstatusFin { get; set; }

    public virtual MttoDetalleOrden IdDetalleOrdenNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;
}
