using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoIncidenciadet
{
    public int IdIncidencia { get; set; }

    public int Consecutivo { get; set; }

    public int Clave { get; set; }

    public int IdLocalizacion { get; set; }

    public string? Observaciones { get; set; }

    public virtual DespTipoIncidencium ClaveNavigation { get; set; } = null!;

    public virtual DespPedidoIncidencium IdIncidenciaNavigation { get; set; } = null!;

    public virtual DespLocalizacionIncidencium IdLocalizacionNavigation { get; set; } = null!;
}
