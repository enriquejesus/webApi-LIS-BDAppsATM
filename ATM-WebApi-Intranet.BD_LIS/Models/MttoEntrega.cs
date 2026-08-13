using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoEntrega
{
    public int IdEntrega { get; set; }

    public DateTime? Fecha { get; set; }

    public string IdUnidad { get; set; } = null!;

    public int? IdRecepcion { get; set; }

    public int? IdMotivo { get; set; }

    public string? Tipo { get; set; }

    public int? IdAutorizo { get; set; }

    public int? IdOrden { get; set; }

    public string? Observaciones { get; set; }

    public virtual PersonalPersonal? IdAutorizoNavigation { get; set; }

    public virtual MttoMotivosSalidum? IdMotivoNavigation { get; set; }

    public virtual MttoRecepcion? IdRecepcionNavigation { get; set; }

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;
}
