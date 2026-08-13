using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AccidentesQuejasysugerencia
{
    public int IdQueja { get; set; }

    public string? IdUnidad { get; set; }

    public int? IdPersonal { get; set; }

    public int? IdDepartamento { get; set; }

    public DateTime? FechaIncidente { get; set; }

    public string? ReqSeg { get; set; }

    public DateTime? FechaSeg { get; set; }

    public string? Detalle { get; set; }

    public int? IdTipo { get; set; }

    public string? Clase { get; set; }

    public int? IdEstatus { get; set; }

    public int? IdDepto { get; set; }

    public virtual EstatusQueja? IdEstatusNavigation { get; set; }

    public virtual TipoQueja? IdTipoNavigation { get; set; }
}
