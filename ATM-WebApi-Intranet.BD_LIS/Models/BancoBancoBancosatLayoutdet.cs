using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoBancoBancosatLayoutdet
{
    public int IdBancosatLayoutdet { get; set; }

    public int Consecutivo { get; set; }

    public string Campo { get; set; } = null!;

    public int IdBancosat { get; set; }

    public virtual BancoBancoBancosat IdBancosatNavigation { get; set; } = null!;
}
