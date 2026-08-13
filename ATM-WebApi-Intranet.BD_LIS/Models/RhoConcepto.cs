using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoConcepto
{
    public int IdConsecutivo { get; set; }

    public int IdArea { get; set; }

    public int IdConcepto { get; set; }

    public int IdEstatus { get; set; }

    public int IdPersonal { get; set; }

    public string NumFolio { get; set; } = null!;

    public DateTime FechaCreacion { get; set; }

    public decimal Monto { get; set; }

    public string Observaciones { get; set; } = null!;

    public int? NoLiquidacion { get; set; }

    public int? IdAreaLiq { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public int? IdSolicitud { get; set; }

    public string? Periodo { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual GeneralEstatus IdEstatusNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario? IdModificoNavigation { get; set; }

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;

    public virtual RhoSolicitudPago? IdSolicitudNavigation { get; set; }

    public virtual TraficoLiquidacion? TraficoLiquidacion { get; set; }
}
