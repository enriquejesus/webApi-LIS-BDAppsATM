using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContMovPolizaContDetDll
{
    public int IdPoliza { get; set; }

    public int NumRenglon { get; set; }

    public int NumPartida { get; set; }

    public int TipoMov { get; set; }

    public int NumNivel { get; set; }

    public int TotalCtas { get; set; }

    public decimal MmCargo { get; set; }

    public decimal MmAbono { get; set; }

    public string Cuenta { get; set; } = null!;

    public string Subcuenta { get; set; } = null!;

    public string Auxiliar1 { get; set; } = null!;

    public string Auxiliar2 { get; set; } = null!;

    public string Auxiliar3 { get; set; } = null!;

    public string Auxiliar4 { get; set; } = null!;

    public string Auxiliar5 { get; set; } = null!;

    public string? ConceptoIndividual { get; set; }

    public string? IdValeDoc { get; set; }

    public string OpcionMenu { get; set; } = null!;

    public string IdUsuario { get; set; } = null!;

    public decimal MontoTipoCambio { get; set; }

    public virtual ContMovPolizaContDll IdPolizaNavigation { get; set; } = null!;
}
