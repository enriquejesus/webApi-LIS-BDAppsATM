using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BcoCtabcopersonal
{
    public int IdPersonal { get; set; }

    public int? IdBanco1 { get; set; }

    public string? Numsuc1 { get; set; }

    public string? Numcta1sueldo { get; set; }

    public string? Numcta1ant { get; set; }

    public int? IdBanco2 { get; set; }

    public string? Numsuc2 { get; set; }

    public string? Numcta2sueldo { get; set; }

    public string? Numcta2ant { get; set; }

    public string? NumNomina { get; set; }

    public string? Rfc { get; set; }

    public string? Email { get; set; }

    public string? Claveidbancaria { get; set; }

    public string ClaveinterbancariaSat { get; set; } = null!;

    public string NumBanxico { get; set; } = null!;

    public string TipoCuenta { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string Apellidop { get; set; } = null!;

    public string Apellidom { get; set; } = null!;

    public int? IdPlazabanxico { get; set; }

    public string NumsucInterb { get; set; } = null!;

    public virtual BancoPlazabanxico? IdPlazabanxicoNavigation { get; set; }
}
