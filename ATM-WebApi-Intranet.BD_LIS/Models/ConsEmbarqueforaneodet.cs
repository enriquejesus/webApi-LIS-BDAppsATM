using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsEmbarqueforaneodet
{
    public int IdEmbfordet { get; set; }

    public int IdEmbforaneo { get; set; }

    public int IdSolicitud { get; set; }

    public int Recepcioncompleta { get; set; }

    public int IdActividadorigenprog { get; set; }

    public int IdActividadorigenreal { get; set; }

    public int IdActividaddestinoprog { get; set; }

    public int IdActividaddestinoreal { get; set; }

    public virtual ConsActividadembarque IdActividaddestinoprogNavigation { get; set; } = null!;

    public virtual ConsActividadembarque IdActividaddestinorealNavigation { get; set; } = null!;

    public virtual ConsActividadembarque IdActividadorigenprogNavigation { get; set; } = null!;

    public virtual ConsActividadembarque IdActividadorigenrealNavigation { get; set; } = null!;

    public virtual ConsEmbarqueforaneo IdEmbforaneoNavigation { get; set; } = null!;

    public virtual ConsSolicitud IdSolicitudNavigation { get; set; } = null!;
}
