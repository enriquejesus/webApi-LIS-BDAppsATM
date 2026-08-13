using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VentanaFiltroalarma
{
    public int IdVentana { get; set; }

    public int IdAlarmaFiltro { get; set; }

    public string? Descripcion { get; set; }

    public string? Condicion { get; set; }

    public string? TipoDato { get; set; }

    public virtual Ventana IdVentanaNavigation { get; set; } = null!;
}
