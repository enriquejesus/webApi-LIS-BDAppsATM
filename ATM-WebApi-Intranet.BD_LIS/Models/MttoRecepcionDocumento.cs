using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoRecepcionDocumento
{
    public int IdRecepcionDocumentos { get; set; }

    public string? DoctoDescripcion { get; set; }

    public string? DoctoUrl { get; set; }

    public int IdRecepcion { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public virtual MttoRecepcion IdRecepcionNavigation { get; set; } = null!;
}
