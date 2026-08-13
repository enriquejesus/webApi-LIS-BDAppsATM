using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalDocumento
{
    public int IdDocumento { get; set; }

    public int IdPersonal { get; set; }

    public string Ruta { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Extension { get; set; } = null!;

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;
}
