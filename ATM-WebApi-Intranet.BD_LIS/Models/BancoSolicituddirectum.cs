using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoSolicituddirectum
{
    public int IdArea { get; set; }

    public int IdConsecutivo { get; set; }

    public DateTime? Fecha { get; set; }

    public int? Status { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? Iva { get; set; }

    public decimal? Total { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public string? Auxiliar1 { get; set; }

    public int? IdSolicitud { get; set; }

    public string? Observaciones { get; set; }

    public string? IdIngreso { get; set; }

    public string? DescCuenta { get; set; }

    public string? DescSubcta { get; set; }

    public string? DescAux1 { get; set; }

    public int? Modulo { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int? IdMonedaBase { get; set; }

    public decimal? MontoTipoCambio { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public int? TransfElectronica { get; set; }

    public int? IdPersonal { get; set; }

    public string? NomPersonal { get; set; }

    public int? IdConcepto { get; set; }
}
