using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoSolicitudPago
{
    public int IdSolicitud { get; set; }

    public int IdArea { get; set; }

    public DateTime FechaSolicitud { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModificacion { get; set; }

    public int IdPersonal { get; set; }

    public string Status { get; set; } = null!;

    public int IdAreabanco { get; set; }

    public int IdCheque { get; set; }

    public decimal MontoSolicitud { get; set; }

    public string Observaciones { get; set; } = null!;

    public int IdTipo { get; set; }

    public DateTime? FechaAplicacion { get; set; }

    public string? Referencia { get; set; }

    public int Dias { get; set; }

    public int Antiguedad { get; set; }

    public int? IdBanco { get; set; }

    public bool? DescuentoLiquidacion { get; set; }

    public int? IdConcepto { get; set; }

    public int? IdBancosat { get; set; }

    public int? IdPeriodicidad { get; set; }

    public int IdReposicion { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public int? IdAreaLiq { get; set; }

    public int? NoLiquidacion { get; set; }

    public string Periodo { get; set; } = null!;

    public int? IdEmbargo { get; set; }

    public decimal SueldoR { get; set; }

    public int? TipoRecibo { get; set; }

    public decimal? TotalPagado { get; set; }

    public int? AniosServicio { get; set; }

    public decimal? UltimoSueldo { get; set; }

    public decimal? IngresoAcumulable { get; set; }

    public decimal? IngresoNoAcumulable { get; set; }

    public int CalculoEspecial { get; set; }

    public DateTime? FManual { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public virtual TraficoBanco? IdBancoNavigation { get; set; }

    public virtual BancoBancoBancosat? IdBancosatNavigation { get; set; }

    public virtual TraficoConcepto? IdConceptoNavigation { get; set; }

    public virtual PersonalPersonalPeriodicidad? IdPeriodicidadNavigation { get; set; }

    public virtual RhoTipoSolicitud IdTipoNavigation { get; set; } = null!;

    public virtual ICollection<RhoConcepto> RhoConceptos { get; set; } = new List<RhoConcepto>();

    public virtual ICollection<RhoSolicitudPagoDet> RhoSolicitudPagoDets { get; set; } = new List<RhoSolicitudPagoDet>();
}
