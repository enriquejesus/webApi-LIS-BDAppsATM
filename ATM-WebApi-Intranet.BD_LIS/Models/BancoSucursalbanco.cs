using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoSucursalbanco
{
    public int IdSucursalbanco { get; set; }

    public string NumSucursal { get; set; } = null!;

    public string NombreSucursal { get; set; } = null!;

    public string? DireccionBanco { get; set; }

    public int IdBco { get; set; }

    public int IdPlaza { get; set; }

    public virtual ICollection<BancoCuentabeneficiario> BancoCuentabeneficiarios { get; set; } = new List<BancoCuentabeneficiario>();

    public virtual BancoBanco IdBcoNavigation { get; set; } = null!;

    public virtual ICollection<TraficoBanco> TraficoBancos { get; set; } = new List<TraficoBanco>();
}
