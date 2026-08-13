using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class HistorialMttoOrden
{
    public int IdHistorial { get; set; }

    public int AreaOrden { get; set; }

    public int IdOrden { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime FechaEstatus { get; set; }

    public string Usuario { get; set; } = null!;

    public virtual MttoOrden MttoOrden { get; set; } = null!;
}
