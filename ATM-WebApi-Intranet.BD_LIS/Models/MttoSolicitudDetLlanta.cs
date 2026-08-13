using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoSolicitudDetLlanta
{
    public int Id { get; set; }

    public int IdSolicitud { get; set; }

    public int Consecutivo { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public string NoEconomico { get; set; } = null!;

    public virtual ComprasInsumo IdInsumoNavigation { get; set; } = null!;

    public virtual MttoSolicitudDet MttoSolicitudDet { get; set; } = null!;

    public virtual Llanta NoEconomicoNavigation { get; set; } = null!;
}
