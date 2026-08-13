using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoBanco
{
    public int IdBco { get; set; }

    public string NumBanco { get; set; } = null!;

    public string NombreBanco { get; set; } = null!;

    public string PaisBanco { get; set; } = null!;

    public string? NumeroIdentificacion { get; set; }

    public string? NombreEmpresa { get; set; }

    public string? Version { get; set; }

    public int? Volumen { get; set; }

    public string? TipoCuenta { get; set; }

    public int? TipoBanco { get; set; }

    public string? NumCliente { get; set; }

    public string RefEmpresa { get; set; } = null!;

    public string RefPago { get; set; } = null!;

    public string Contrato { get; set; } = null!;

    public int IdBancosat { get; set; }

    public virtual ICollection<BancoConfigarchivo> BancoConfigarchivos { get; set; } = new List<BancoConfigarchivo>();

    public virtual ICollection<BancoMonedaconfiginterfase> BancoMonedaconfiginterfases { get; set; } = new List<BancoMonedaconfiginterfase>();

    public virtual ICollection<BancoPlazaconfiginterfase> BancoPlazaconfiginterfases { get; set; } = new List<BancoPlazaconfiginterfase>();

    public virtual ICollection<BancoSucursalbanco> BancoSucursalbancos { get; set; } = new List<BancoSucursalbanco>();
}
