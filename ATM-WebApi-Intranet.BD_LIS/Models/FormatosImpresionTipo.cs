using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FormatosImpresionTipo
{
    public int IdTipoFormato { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<FormatosImpresion> FormatosImpresions { get; set; } = new List<FormatosImpresion>();
}
