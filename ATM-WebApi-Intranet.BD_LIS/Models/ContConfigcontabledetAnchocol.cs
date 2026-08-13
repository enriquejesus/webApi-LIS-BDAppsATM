using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigcontabledetAnchocol
{
    public int IdContconfigcontabledetAnchocol { get; set; }

    public string IdUsuario { get; set; } = null!;

    public int IdConfigcuenta { get; set; }

    public int? Segmento1 { get; set; }

    public int? Segmento2 { get; set; }

    public int? Segmento3 { get; set; }

    public int? Segmento4 { get; set; }

    public int? Segmento5 { get; set; }

    public int? Segmento6 { get; set; }

    public int? Descripcion { get; set; }

    public int? TipoMovimientoDescripcion { get; set; }

    public int? Contabiliza { get; set; }

    public int? ClaveContable { get; set; }

    public int? ValorCveContable { get; set; }

    public int? OrdenContabilizado { get; set; }

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
