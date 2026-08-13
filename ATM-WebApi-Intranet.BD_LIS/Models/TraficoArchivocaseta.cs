using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoArchivocaseta
{
    public string NumTarjeta { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string Archivo { get; set; } = null!;

    public int Consecutivo { get; set; }

    public int? IdCasetafact { get; set; }

    public string? Periodo { get; set; }

    public int? IdProveedor { get; set; }

    public int? Clase { get; set; }

    public string? NombreCaseta { get; set; }

    public string? NombreCarril { get; set; }

    public decimal MontoImporte { get; set; }

    public int? IdCasetaviaje { get; set; }

    public int? IdCasetafactreconocido { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public int? NoConciliacion { get; set; }

    public int? IdArea { get; set; }

    public int? StatusArchivo { get; set; }

    public int? IdRecepfact { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int? Consideraconsulta { get; set; }

    public int? IdAreaviaje { get; set; }

    public int? NoViaje { get; set; }

    public int? Autorizado { get; set; }

    public string NumFactura { get; set; } = null!;

    public int Reclamo { get; set; }

    public int EnvioCxp { get; set; }

    public string StatusReclamo { get; set; } = null!;

    public int FolioReclamo { get; set; }

    public string Unidad { get; set; } = null!;

    public decimal MontoFacturado { get; set; }

    public decimal MontoCorrecto { get; set; }

    public decimal AbonoAjuste { get; set; }

    public decimal CargoAjuste { get; set; }

    public string PeriodoAjuste { get; set; } = null!;

    public int IdFactPeriodoAjuste { get; set; }

    public string FolioAjuste { get; set; } = null!;

    public int NoAplicar { get; set; }

    public int IdAreaLiq { get; set; }

    public string NoLiquidacion { get; set; } = null!;

    public DateTime? FechaFactura { get; set; }

    public int CruceRepetido { get; set; }

    public int CrucePagado { get; set; }

    public int? IdConfig { get; set; }

    public int? IdRelacion { get; set; }

    public int IdTipoMoneda { get; set; }

    public int IdIva { get; set; }

    public int IdSegmentacion { get; set; }

    public virtual TraficoCasetaFact? IdCasetafactNavigation { get; set; }

    public virtual TraficoCasetaviaje? IdCasetaviajeNavigation { get; set; }

    public virtual GeneralRevconfigarchivo? IdConfigNavigation { get; set; }

    public virtual GeneralIva IdIvaNavigation { get; set; } = null!;

    public virtual TraficoArchivoCasetasSegmentado IdSegmentacionNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;
}
