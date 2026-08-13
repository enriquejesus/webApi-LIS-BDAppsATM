using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VistaConsultadet
{
    public string? Nombre { get; set; }

    public int Consecutivo { get; set; }

    public string NombreColumna { get; set; } = null!;

    public string? TipoDato { get; set; }

    public int IdVista { get; set; }

    public int Orden { get; set; }

    public int Requerido { get; set; }

    public string? Formato { get; set; }

    public int AnchoColumna { get; set; }

    public string? Alinear { get; set; }

    public int Editar { get; set; }

    public string Alias { get; set; } = null!;

    public int Visible { get; set; }

    public string? AnchoTipo { get; set; }

    public virtual Vistum IdVistaNavigation { get; set; } = null!;
}
