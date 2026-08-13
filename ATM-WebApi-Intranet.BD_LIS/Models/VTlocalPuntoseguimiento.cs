using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VTlocalPuntoseguimiento
{
    public string IdUnidad { get; set; } = null!;

    public int IdMovimiento { get; set; }

    public int IdPuntointeres { get; set; }

    public string DescPuntointeres { get; set; } = null!;

    public int ClasificacionPunto { get; set; }

    public int IdStatus { get; set; }

    public int IdSolicitud { get; set; }

    public int IdTipoSeg { get; set; }

    public int IdSigstatus { get; set; }

    public string TipoAccion { get; set; } = null!;
}
