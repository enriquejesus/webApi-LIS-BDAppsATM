using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoPlazabanxico
{
    public int IdPlazabanxico { get; set; }

    public string NumPlaza { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<BancoCuentabeneficiario> BancoCuentabeneficiarios { get; set; } = new List<BancoCuentabeneficiario>();

    public virtual ICollection<BcoCtabcopersonal> BcoCtabcopersonals { get; set; } = new List<BcoCtabcopersonal>();
}
