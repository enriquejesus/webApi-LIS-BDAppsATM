using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConvenioChryslerVentana
{
    public int IdUnico { get; set; }

    public int? IdConvenioChrysler { get; set; }

    public string? Descripcion { get; set; }

    public TimeOnly? LlegadaOrigen { get; set; }

    public TimeOnly? SalidaOrigen { get; set; }

    public decimal? Transito { get; set; }

    public TimeOnly? LlegadaDestino { get; set; }

    public virtual ConveniosChrysler? IdConvenioChryslerNavigation { get; set; }
}
