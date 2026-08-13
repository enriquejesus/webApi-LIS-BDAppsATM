using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContMovPolizaContableDet
{
    public int IdPoliza { get; set; }

    public int NumRenglon { get; set; }

    public int NumPartida { get; set; }

    public int TipoMov { get; set; }

    public int? NumNivel { get; set; }

    public int? TotalCtas { get; set; }

    public int? IdConcepto { get; set; }

    public decimal? MmCargo { get; set; }

    public decimal? MmAbono { get; set; }

    public string? Area { get; set; }

    public string Cuenta { get; set; } = null!;

    public string Subcuenta { get; set; } = null!;

    public string Auxiliar1 { get; set; } = null!;

    public string Auxiliar2 { get; set; } = null!;

    public string Auxiliar3 { get; set; } = null!;

    public string Auxiliar4 { get; set; } = null!;

    public string Auxiliar5 { get; set; } = null!;

    public string? ConceptoIndividual { get; set; }

    public string? IdValeDoc { get; set; }

    public string? OpcionMenu { get; set; }

    public string? IdUsuario { get; set; }

    public string? Depto { get; set; }

    public string? TipoConcepto { get; set; }

    public string? NoLiquidacionRegimen { get; set; }

    public string? CuentaEntrada { get; set; }

    public string? CuentaSalida { get; set; }

    public string? ManejaDeptos { get; set; }

    public string? NumFactura { get; set; }

    public int? IdPolizaregimen { get; set; }

    public int? NumRenregimen { get; set; }

    public int? IdEstructuraCuenta { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public virtual ContMovReferenciaResuman? ContMovReferenciaResuman { get; set; }

    public virtual ContMovPolizaContable IdPolizaNavigation { get; set; } = null!;
}
