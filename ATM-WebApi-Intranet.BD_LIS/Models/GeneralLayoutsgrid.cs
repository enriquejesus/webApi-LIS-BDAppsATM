using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralLayoutsgrid
{
    public int IdLayout { get; set; }

    public int IdUnico { get; set; }

    public string UwgName { get; set; } = null!;

    public string IdUsuario { get; set; } = null!;

    public string LayoutXml { get; set; } = null!;

    public string GroupByCols { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
