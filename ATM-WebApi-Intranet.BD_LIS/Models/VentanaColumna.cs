using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VentanaColumna
{
    public int IdVentana { get; set; }

    public int Consecutivo { get; set; }

    public string Nombre { get; set; } = null!;

    public string? NombreInterno { get; set; }

    public string? TipoDato { get; set; }

    public string Formato { get; set; } = null!;

    public int AnchoColumna { get; set; }

    public string Alinear { get; set; } = null!;

    public string Alias { get; set; } = null!;

    public int Requerido { get; set; }

    public int Visible { get; set; }

    public int Editar { get; set; }

    public string? AnchoTipo { get; set; }

    public virtual Ventana IdVentanaNavigation { get; set; } = null!;
}
