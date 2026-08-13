using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoCuentaTipocuentum
{
    public string TipoCuenta { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public virtual ICollection<BancoCuentabeneficiario> BancoCuentabeneficiarios { get; set; } = new List<BancoCuentabeneficiario>();
}
