using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCombustible
{
    public int IdArea { get; set; }

    public int IdCombustible { get; set; }

    public string NoConsecutivo { get; set; } = null!;

    public int NoViaje { get; set; }

    public int IdProveedor { get; set; }

    public decimal CantidadComb { get; set; }

    public string TipoComb { get; set; } = null!;

    public decimal MontoComb { get; set; }

    public string StatusDocto { get; set; } = null!;

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public decimal? CantSaldocomb { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public decimal? Iva { get; set; }

    public string? Observaciones { get; set; }

    public int? TipoCarga { get; set; }

    public DateTime? FechaDoc { get; set; }

    public string? NoPoliza { get; set; }

    public int? IdCombfact { get; set; }

    public int? Almacen { get; set; }

    public decimal FactorIva { get; set; }

    public int IdIva { get; set; }

    public string? IdUnidad { get; set; }

    public int? LocalForaneo { get; set; }

    public int IdOperador { get; set; }

    public int? IdPago { get; set; }

    public int? NoLiquidacion { get; set; }

    public int? AreaLiq { get; set; }

    public string? NumFact { get; set; }

    public decimal MontoIeps { get; set; }

    public string? IdModifico { get; set; }

    public string? IdAutorizo { get; set; }

    public DateTime? FechaModifico { get; set; }

    public DateTime? FechaAutorizo { get; set; }

    public int IdAsignacion { get; set; }

    public int? IdAreaviaje { get; set; }

    public int? IdPlazaorigen { get; set; }

    public string? IdCancelo { get; set; }

    public DateTime? FechaCancelo { get; set; }

    public decimal MontoPrecio { get; set; }

    public int? KmsFinales { get; set; }

    public int RebasaPresupuesto { get; set; }

    public int TipoAutorizacion { get; set; }

    public int IdCompania { get; set; }

    public int Impreso { get; set; }

    public int Foraneo { get; set; }

    public int KmsActuales { get; set; }

    public int? KmsHorometro { get; set; }

    public int? KmsIni { get; set; }

    public int? KmsFin { get; set; }

    public decimal? LtsCarga { get; set; }

    public decimal? DifLts { get; set; }

    public decimal? RendBase { get; set; }

    public decimal? RendComputadora { get; set; }

    public decimal? Bonificacion { get; set; }

    public decimal? Descto { get; set; }

    public decimal LtsForaneos { get; set; }

    public decimal LtsTolerancia { get; set; }

    public decimal? LtsReales { get; set; }

    public decimal DescuentoLts { get; set; }

    public decimal BonificacionLts { get; set; }

    public int? KmsActualesvale { get; set; }

    public int? KmsRecorridosvale { get; set; }

    public decimal? RendReal { get; set; }

    public int? ReinicioOdometro { get; set; }

    public string? TipoValeConvenio { get; set; }

    public string? IdIngresoValext { get; set; }

    public decimal? PrecioXLto { get; set; }

    public decimal? LitrosAutorizados { get; set; }

    public int? KmsUnidad { get; set; }

    public int? IdConciliacion { get; set; }

    public string? NoFactura { get; set; }

    public decimal? CantidadComb2 { get; set; }

    public decimal? MontoComb2 { get; set; }

    public decimal? MontoPrecio2 { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdAreaCaptura { get; set; }

    public int? IdAreaPreliq { get; set; }

    public int? NoPreliq { get; set; }

    public int Odometro { get; set; }

    public decimal RendRealvale { get; set; }

    public decimal DieselReseteo { get; set; }

    public decimal DifLtsvale { get; set; }

    public decimal RendManejo { get; set; }

    public decimal PresionPedal { get; set; }

    public decimal PorcManejoBaja { get; set; }

    public decimal LtsBaja { get; set; }

    public decimal VelMaxima { get; set; }

    public int HrsBajaH { get; set; }

    public int HrsBajaM { get; set; }

    public virtual DespAsignacion IdAsignacionNavigation { get; set; } = null!;

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual ValesConciliacion? IdConciliacionNavigation { get; set; }

    public virtual PersonalPersonal IdOperadorNavigation { get; set; } = null!;

    public virtual TraficoProveedor IdProveedorNavigation { get; set; } = null!;
}
