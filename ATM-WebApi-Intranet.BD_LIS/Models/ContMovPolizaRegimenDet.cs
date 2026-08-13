using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContMovPolizaRegimenDet
{
    public int IdPoliza { get; set; }

    public int NumRenglon { get; set; }

    public int NumPartida { get; set; }

    public string? ConceptoIndividual { get; set; }

    public string? Cuenta { get; set; }

    public int? TipoMov { get; set; }

    public int? NumNivel { get; set; }

    public decimal? MmCargo { get; set; }

    public decimal? MmAbono { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public string? Auxiliar2 { get; set; }

    public string? Auxiliar3 { get; set; }

    public string? Auxiliar4 { get; set; }

    public string? Auxiliar5 { get; set; }

    public string? ManejaDeptos { get; set; }

    public int? IdPolizafuente { get; set; }

    public string? IdentificadorPolizafuente { get; set; }

    public int? IdModulofuente { get; set; }

    public string? IdValeDocfuente { get; set; }

    public DateTime? FechaConciliacion { get; set; }

    public int? IdEstructuraCtaOrigen { get; set; }

    public int? IdEstructuraCtaRegimen { get; set; }

    public int? TotalCtas { get; set; }

    public virtual ContMovPolizaRegiman IdPolizaNavigation { get; set; } = null!;
}
