using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAccionesCatalogo
{
    public int NoAccionMacro { get; set; }

    public int TipoAccion { get; set; }

    public string? DescripcionAccion { get; set; }

    public string? Camposrequeridos { get; set; }

    public string Status { get; set; } = null!;

    public int ActualizaCampofecha { get; set; }

    public int Orden { get; set; }

    public virtual ICollection<DespAccionesMacro> DespAccionesMacros { get; set; } = new List<DespAccionesMacro>();

    public virtual ICollection<DespTiposegdetAccion> DespTiposegdetAccions { get; set; } = new List<DespTiposegdetAccion>();

    public virtual ICollection<DespMacrosCamposrequerido> IdCampoRequeridos { get; set; } = new List<DespMacrosCamposrequerido>();
}
