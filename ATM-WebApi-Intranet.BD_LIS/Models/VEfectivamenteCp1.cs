using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VEfectivamenteCp1
{
    public int? IdTipogrupo { get; set; }

    public string Tipogrupo { get; set; } = null!;

    public int IdCierre { get; set; }

    public string DocCierre { get; set; } = null!;

    public string? Datoscierre { get; set; }

    public DateTime? FechaDoccierre { get; set; }

    public int IdApertura { get; set; }

    public string DocApertura { get; set; } = null!;

    public string? Datosapertura { get; set; }

    public DateTime? FechaDocapertura { get; set; }

    public string? NoPolizafin { get; set; }

    public int? Periodo { get; set; }

    public int? IdBanco { get; set; }

    public int Tipocolumna { get; set; }

    public string DescColumna { get; set; } = null!;

    public int? IdIva { get; set; }

    public int? IdRetencion { get; set; }

    public decimal? Subtotal { get; set; }

    public decimal? Subtotaldeducible { get; set; }

    public decimal? Iva0 { get; set; }

    public decimal? Iva10 { get; set; }

    public decimal? Iva15 { get; set; }

    public decimal? Iva11 { get; set; }

    public decimal? Iva16 { get; set; }

    public decimal? Iva8 { get; set; }

    public decimal? Ivaexento { get; set; }

    public decimal? Ivadeducible { get; set; }

    public decimal? Ivanoobjeto { get; set; }

    public decimal? Retivahono { get; set; }

    public decimal? Ret4 { get; set; }

    public decimal? Ret16 { get; set; }

    public decimal? Rethon { get; set; }

    public decimal? Retarr { get; set; }

    public decimal? Retotro { get; set; }

    public decimal? Retivaarre { get; set; }

    public decimal? Total { get; set; }

    public decimal? Deducciones { get; set; }

    public decimal? Fluctuacion { get; set; }

    public int Idmovfiscal { get; set; }

    public int? TipoDocCxP { get; set; }
}
