using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespFianzasOld
{
    public int IdFianza { get; set; }

    public DateTime? FTramite { get; set; }

    public int? AnioSemana { get; set; }

    public int? CpDestino { get; set; }

    public string? RefTrafico { get; set; }

    public decimal? PesoEstimado { get; set; }

    public decimal? TipoCambio { get; set; }

    public decimal? FactorMulta { get; set; }

    public int? PlazoRet { get; set; }

    public string? Status { get; set; }

    public DateTime? IntFecha { get; set; }

    public int? IntModulo { get; set; }

    public int? IntAduana { get; set; }

    public DateTime? RetFecha { get; set; }

    public int? RetModulo { get; set; }

    public int? RetAduana { get; set; }

    public DateTime? FVencimiento { get; set; }

    public string? RLinea { get; set; }

    public string? RIdRemolque { get; set; }

    public decimal? RValorNom { get; set; }

    public string? RFracArancelaria { get; set; }

    public decimal? RValAdvalorem { get; set; }

    public decimal? RGtiaPrendaria { get; set; }

    public decimal? RTotal { get; set; }

    public string? RCveAbrevtran { get; set; }

    public string? RCvePaisorigen { get; set; }

    public decimal? RTasaAdvalorem { get; set; }

    public string? CLinea { get; set; }

    public string? CIdContenedor { get; set; }

    public decimal? CValorNom { get; set; }

    public string? CFracArancelaria { get; set; }

    public decimal? CValAdvalorem { get; set; }

    public decimal? CGtiaPrendaria { get; set; }

    public decimal? CTotal { get; set; }

    public string? CCveAbrevtran { get; set; }

    public string? CCvePaisorigen { get; set; }

    public decimal? CTasaAdvalorem { get; set; }

    public string? Representante { get; set; }

    public int? FolioSaait { get; set; }

    public int? IdAgentead { get; set; }

    public int? IdDestino { get; set; }

    public int? TipoViaje { get; set; }

    public string? Observaciones { get; set; }

    public string? Cancelada { get; set; }

    public DateTime? FCancelacion { get; set; }

    public string? ObsCancelacion { get; set; }
}
