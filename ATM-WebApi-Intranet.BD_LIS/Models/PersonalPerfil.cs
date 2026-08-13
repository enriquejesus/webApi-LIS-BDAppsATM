using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalPerfil
{
    public int IdPerfil { get; set; }

    public int IdTipoperfil { get; set; }

    public int IdPersonal { get; set; }

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual PersonalTipoperfil IdTipoperfilNavigation { get; set; } = null!;
}
