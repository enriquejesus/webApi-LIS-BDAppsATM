using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContRangoCuentum
{
    public int IdRango { get; set; }

    public int NumRango { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Segmento1Ini { get; set; } = null!;

    public string Segmento2Ini { get; set; } = null!;

    public string Segmento3Ini { get; set; } = null!;

    public string Segmento4Ini { get; set; } = null!;

    public string Segmento5Ini { get; set; } = null!;

    public string Segmento6Ini { get; set; } = null!;

    public string Segmento1Fin { get; set; } = null!;

    public string Segmento2Fin { get; set; } = null!;

    public string Segmento3Fin { get; set; } = null!;

    public string Segmento4Fin { get; set; } = null!;

    public string Segmento5Fin { get; set; } = null!;

    public string Segmento6Fin { get; set; } = null!;

    public int IdConfigcuenta { get; set; }

    public int IdClasificacion { get; set; }

    public int IdTiporango { get; set; }

    public virtual ICollection<ContCuentum> ContCuenta { get; set; } = new List<ContCuentum>();

    public virtual ContRangoClasificacion IdClasificacionNavigation { get; set; } = null!;

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual ContRangoTipo IdTiporangoNavigation { get; set; } = null!;
}
