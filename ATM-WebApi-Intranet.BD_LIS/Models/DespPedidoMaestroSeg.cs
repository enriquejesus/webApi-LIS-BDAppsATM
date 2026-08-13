using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoMaestroSeg
{
    public int IdPedidoMaestro { get; set; }

    public int IdTipoServicioSimple { get; set; }

    public int ConsecStatus { get; set; }

    public string EstatusSeg { get; set; } = null!;

    public DateTime FechaStatus { get; set; }

    public virtual DespPedidoMaestro IdPedidoMaestroNavigation { get; set; } = null!;
}
