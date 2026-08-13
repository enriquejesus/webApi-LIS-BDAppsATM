using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoEmbargo
{
    public int IdEmbargo { get; set; }

    public int? IdTipoAdeudo { get; set; }

    public string NumEmbargo { get; set; } = null!;

    public int IdArea { get; set; }

    public DateTime FechaEmbargo { get; set; }

    public string StatusEmbargo { get; set; } = null!;

    public int? IdPersonal { get; set; }

    public string? ObservacionesEmbargo { get; set; }

    public decimal PorcentEmbargo { get; set; }

    public string? ObservacionesCancelacion { get; set; }

    public DateTime? FechaCancelado { get; set; }

    public int? IdCategoria { get; set; }

    public decimal MontoFijo { get; set; }

    public int IdConcepto { get; set; }

    public int TipoCuota { get; set; }

    public int TipoDescto { get; set; }

    public string Espension { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public string IdModifico { get; set; } = null!;

    public int TipoFondo { get; set; }

    public int Periodo { get; set; }

    public decimal MontoLimite { get; set; }

    public decimal TotalAhorrado { get; set; }

    public decimal TotalEntregado { get; set; }

    public DateTime? FechaEntregaPar { get; set; }

    public DateTime? FechaEntregaTot { get; set; }

    public string TipoDescuento { get; set; } = null!;

    public int Impuestos { get; set; }

    public int? IdAreaAfecta { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? NoLiquidacion { get; set; }

    public int? IdAreaLiq { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual PersonalPersonal? IdPersonalNavigation { get; set; }

    public virtual RhoTipoAdeudo? IdTipoAdeudoNavigation { get; set; }
}
