using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoDetalle
{
    public int IdPedidopk { get; set; }

    public string Grr { get; set; } = null!;

    public string PedidoCliente { get; set; } = null!;

    public string RefAlmacen { get; set; } = null!;

    public string RefDestinatario { get; set; } = null!;

    public int ChkCita { get; set; }

    public int ChkEspecial { get; set; }

    public int ChkUrgente { get; set; }

    public int ChkRecojo { get; set; }

    public int NumInternoTms { get; set; }

    public string TipoDocumento { get; set; } = null!;

    public string TipoDocRefDest { get; set; } = null!;

    public string UbigeoOrigen { get; set; } = null!;

    public string UbigeoDest { get; set; } = null!;

    public decimal ValorMercaderia { get; set; }

    public int IdFlota { get; set; }

    public virtual DespPedido IdPedidopkNavigation { get; set; } = null!;
}
