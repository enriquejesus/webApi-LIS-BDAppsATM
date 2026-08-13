using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContMovPolizaCaratulaDet
{
    public int IdPoliza { get; set; }

    public int NumRenglon { get; set; }

    public int NumPartida { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public string? Auxiliar2 { get; set; }

    public string? Auxiliar3 { get; set; }

    public string? Auxiliar4 { get; set; }

    public string? Auxiliar5 { get; set; }

    public int? TipoMov { get; set; }

    public string? ConceptoIndividual { get; set; }

    public int? NumNivel { get; set; }

    public string? IdValeDoc { get; set; }

    public string? OpcionMenu { get; set; }

    public string? IdUsuario { get; set; }

    public decimal? MmCargo { get; set; }

    public decimal? MmAbono { get; set; }

    public int? TotalCtas { get; set; }

    public string? Depto { get; set; }

    public int? IdConcepto { get; set; }

    public string? TipoConcepto { get; set; }

    public string? NoLiquidacionRegimen { get; set; }

    public string? ManejaDeptos { get; set; }

    public string? CuentaEntrada { get; set; }

    public string? CuentaSalida { get; set; }

    public virtual ContMovPolizaCaratula IdPolizaNavigation { get; set; } = null!;
}
