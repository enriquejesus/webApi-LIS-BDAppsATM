using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSeguimientoCobranza
{
    public int IdConsecutivo { get; set; }

    public string? NumGuia { get; set; }

    public int? EstatusCobro { get; set; }

    public DateTime? FechaEstatus { get; set; }

    public DateTime? FechaSigEstatus { get; set; }

    public int? ResponsableSigEstatus { get; set; }

    public string? Comentarios { get; set; }

    public virtual TraficoGuium? NumGuiaNavigation { get; set; }

    public virtual PersonalPersonal? ResponsableSigEstatusNavigation { get; set; }
}
