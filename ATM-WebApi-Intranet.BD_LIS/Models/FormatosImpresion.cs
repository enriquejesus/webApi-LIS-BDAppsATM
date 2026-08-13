using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FormatosImpresion
{
    public int IdFormato { get; set; }

    public int IdTipoFormato { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateOnly FechaCreacion { get; set; }

    public DateOnly FechaModificacion { get; set; }

    public string Formato { get; set; } = null!;

    public bool Estandar { get; set; }

    public virtual FormatosImpresionTipo IdTipoFormatoNavigation { get; set; } = null!;
}
