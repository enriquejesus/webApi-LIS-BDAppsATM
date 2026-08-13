using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespMacrosCamposrequerido
{
    public int IdCampoRequerido { get; set; }

    public string NombreCampo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int TipoDato { get; set; }

    public virtual ICollection<DespAccionesCatalogo> NoAccionMacros { get; set; } = new List<DespAccionesCatalogo>();
}
