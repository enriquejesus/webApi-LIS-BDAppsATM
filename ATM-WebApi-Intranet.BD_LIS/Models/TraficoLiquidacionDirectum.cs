using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoLiquidacionDirectum
{
    public int IdLiqdir { get; set; }

    public int IdArea { get; set; }

    public int IdPersonal { get; set; }

    public int IdBancosat { get; set; }

    public int IdPeriodicidad { get; set; }

    public DateTime FPago { get; set; }

    public DateTime? FInicial { get; set; }

    public DateTime? FFinal { get; set; }

    public string? Estatus { get; set; }

    public int? NoLiquidacion { get; set; }

    public int TipoRecibo { get; set; }

    public decimal TotalPagado { get; set; }

    public int AniosServicio { get; set; }

    public decimal UltimoSueldo { get; set; }

    public decimal IngresoAcumulable { get; set; }

    public decimal IngresoNoAcumulable { get; set; }

    public int ClasificaRecibo { get; set; }

    public int IdSolicitudPago { get; set; }

    public virtual TraficoTipoReciboDirecto ClasificaReciboNavigation { get; set; } = null!;

    public virtual ICollection<GeneralCfdiRelacionado> GeneralCfdiRelacionados { get; set; } = new List<GeneralCfdiRelacionado>();
}
