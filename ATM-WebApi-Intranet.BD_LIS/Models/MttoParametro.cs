using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoParametro
{
    public int IdArea { get; set; }

    public decimal CostoMagna { get; set; }

    public decimal CostoNova { get; set; }

    public decimal CostoDisel { get; set; }

    public decimal CostoMagnasin { get; set; }

    public decimal CostoPremium { get; set; }

    public decimal CostoDieselsin { get; set; }

    public decimal CostoGas { get; set; }

    public string TituloReporte { get; set; } = null!;

    public string LogoReporte { get; set; } = null!;

    public string ImprimeLogo { get; set; } = null!;

    public decimal? CostoLubricantes { get; set; }

    public string? CalculaKmsDia { get; set; }

    public string? CombustibleCompleto { get; set; }

    public DateTime? FActualizacion { get; set; }

    public decimal? CostoManoObra { get; set; }

    public string? Prefijo { get; set; }

    public decimal? Iva { get; set; }

    public int? PorcPartes { get; set; }

    public int? PorcMo { get; set; }

    public int? PorcTe { get; set; }

    public string? IdInsumo { get; set; }

    public int? IdAlmacenKiosco { get; set; }

    public int? IdDeptoSolicita { get; set; }

    public string? UnidadComodin { get; set; }

    public string KioscoDos { get; set; } = null!;
}
