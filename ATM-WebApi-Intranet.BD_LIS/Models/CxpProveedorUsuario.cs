using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpProveedorUsuario
{
    public int IdConsecutivo { get; set; }

    public int? IdProveedor { get; set; }

    public string? CorreoUsuario { get; set; }

    public string? NombreUsuario { get; set; }

    public string? ClaveUsuario { get; set; }

    public virtual CxpProveedor? IdProveedorNavigation { get; set; }
}
