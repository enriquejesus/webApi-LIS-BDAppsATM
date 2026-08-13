using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoSolicitudDetImagene
{
    public int IdFoto { get; set; }

    public int? IdSolicitud { get; set; }

    public int? Consecutivo { get; set; }

    public string? NombreImagen { get; set; }

    public DateTime? FechaIngreso { get; set; }
}
