using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralHistorychangeprocess
{
    public int IdChange { get; set; }

    public string IdModulo { get; set; } = null!;

    public string NombreProceso { get; set; } = null!;

    public string? Folio { get; set; }

    public string? DescCambios { get; set; }

    public DateTime Fecha { get; set; }

    public string IdUsuario { get; set; } = null!;

    public string DescAccion { get; set; } = null!;

    public virtual SeguridadModulo IdModuloNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
