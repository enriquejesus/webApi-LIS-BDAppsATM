using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpProveedorExpediente
{
    public int IdExpediente { get; set; }

    public int IdProveedor { get; set; }

    public string NombreArchivo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int IdTipoArchivo { get; set; }

    public string IdModulo { get; set; } = null!;

    public string IdUsuario { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int IdProveedorCompras { get; set; }

    public virtual SeguridadModulo IdModuloNavigation { get; set; } = null!;

    public virtual CxpProveedor IdProveedorNavigation { get; set; } = null!;

    public virtual CxpTipoArchivo IdTipoArchivoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
