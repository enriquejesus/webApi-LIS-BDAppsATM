using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoAnticipo
{
    public int IdArea { get; set; }

    public int NoAnticipo { get; set; }

    public int NoViaje { get; set; }

    public DateTime FechaAnticipo { get; set; }

    public decimal MontoAnticipo { get; set; }

    public string StatusAnticipo { get; set; } = null!;

    public decimal MontoAnticipoIva { get; set; }

    public DateTime? FechaEntrega { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? Observaciones { get; set; }

    public int? IdAreaLiq { get; set; }

    public int TransferNomina { get; set; }

    public decimal MontoDevo { get; set; }

    public int? TipoAnticipo { get; set; }

    public int? IdOperador { get; set; }

    public decimal? ImporteMaximo { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public int? IdPago { get; set; }

    public int? IdCheque { get; set; }

    public int NoViajeant { get; set; }

    public int IdAreapago { get; set; }

    public int IdAreaviaje { get; set; }

    public int IdAreaviajeant { get; set; }

    public int IdAsignacionant { get; set; }

    public int IdAsignacion { get; set; }

    public int? IdPlazaorigen { get; set; }

    public int? ModuloPago { get; set; }

    public DateTime? FechaPago { get; set; }

    public string? ReferenciaPago { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int Clasificacion { get; set; }

    public int? IdPrestamo { get; set; }

    public int GeneradoLiquidacion { get; set; }

    public int NoLiquidacion { get; set; }

    public int IdAreaLiquidacion { get; set; }

    public int? IdAreaOrigen { get; set; }

    public int IdCompania { get; set; }

    public int RebasaPresupuesto { get; set; }

    public int TipoAutorizacion { get; set; }

    public int Impreso { get; set; }

    public int? IdAreaoste { get; set; }

    public int? IdValeoste { get; set; }

    public string? TipoAnticipoConvenio { get; set; }

    public string? IdIngresoAntext { get; set; }

    public int Extraordinario { get; set; }

    public int CargoMonedero { get; set; }

    public int? AnticipoEspecial { get; set; }

    public string? StatusSap { get; set; }

    public string? LogSap { get; set; }

    public int? IdClasificacion { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public decimal TipoCambioConvenido { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdPrestamoTransfer { get; set; }

    public int? Autorizado { get; set; }

    public int? NaturalezaAnticipo { get; set; }

    public int? IdAreaPreliq { get; set; }

    public int? NoPreliq { get; set; }

    public string MetodoDePago { get; set; } = null!;

    public virtual GeneralArea IdAreapagoNavigation { get; set; } = null!;

    public virtual DespAsignacion IdAsignacionNavigation { get; set; } = null!;

    public virtual BancoCheque? IdChequeNavigation { get; set; }

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario? IdIngresoNavigation { get; set; }

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;

    public virtual ICollection<TraficoRenglonAnticipo> TraficoRenglonAnticipos { get; set; } = new List<TraficoRenglonAnticipo>();
}
