using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoRegimenAduanero
{
    public int? IdPedido { get; set; }

    public int? IdArea { get; set; }

    public int? IdRegimenAduanero { get; set; }
}
