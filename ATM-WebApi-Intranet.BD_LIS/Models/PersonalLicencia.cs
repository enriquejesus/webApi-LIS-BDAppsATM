using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalLicencia
{
    public int IdLicencia { get; set; }

    public int IdPersonal { get; set; }

    public string? FolioLicencia { get; set; }

    public string? TipoLicencia { get; set; }

    public DateTime? FechaVenceLicencia { get; set; }

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;
}
