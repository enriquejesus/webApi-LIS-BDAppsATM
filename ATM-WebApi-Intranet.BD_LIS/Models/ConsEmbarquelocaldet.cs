using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsEmbarquelocaldet
{
    public int IdEmblocdet { get; set; }

    public int IdEmblocal { get; set; }

    public int IdSolicitud { get; set; }

    public int Realizacion { get; set; }

    public int Tipo { get; set; }

    public string Referenciapago { get; set; } = null!;

    public string Referenciaentrega { get; set; } = null!;

    public virtual ConsEmbarquelocal IdEmblocalNavigation { get; set; } = null!;

    public virtual ConsSolicitud IdSolicitudNavigation { get; set; } = null!;
}
