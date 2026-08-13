using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoCuotaExtraordinarium
{
    public string? PeriodoExtraor { get; set; }

    public DateTime? FechaExtraor { get; set; }

    public int? IdTipoAdeudo { get; set; }

    public DateTime? FechaAplicaExtraor { get; set; }

    public DateTime? FechaExpiraExtraor { get; set; }

    public int IdExtraor { get; set; }

    public int? IdArea { get; set; }

    public int? IdCategoria { get; set; }

    public decimal? MontoExtraor { get; set; }

    public string? NumExtraor { get; set; }

    public string? ObservacionesExtraor { get; set; }

    public string? TipoDescuentoExtraor { get; set; }

    public decimal? MontoTotalExtraor { get; set; }

    public virtual GeneralArea? IdAreaNavigation { get; set; }

    public virtual PersonalCatalogoCategorium? IdCategoriaNavigation { get; set; }

    public virtual RhoTipoAdeudo? IdTipoAdeudoNavigation { get; set; }
}
