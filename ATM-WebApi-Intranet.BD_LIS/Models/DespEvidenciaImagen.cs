using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespEvidenciaImagen
{
    public int IdImgevidencia { get; set; }

    public int IdPedidopk { get; set; }

    public string? Imgevidencia { get; set; }

    public DateTime? Fechaimg { get; set; }

    public int? IdEvidenciaRoutech { get; set; }

    public string? Descripcion { get; set; }

    public string VisibleCont { get; set; } = null!;

    public double? Lat { get; set; }

    public double? Lon { get; set; }

    public virtual DespPedido IdPedidopkNavigation { get; set; } = null!;
}
