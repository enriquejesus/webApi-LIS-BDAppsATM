using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoUbicacion
{
    public int IdPedidoUbicacion { get; set; }

    public int IdArea { get; set; }

    public int IdPedido { get; set; }

    public int Consecutivo { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdDestino { get; set; }

    public int? IdRecogerEn { get; set; }

    public int? IdEntregarEn { get; set; }

    public DateTime? FCariniProg { get; set; }

    public DateTime? FCarfinProg { get; set; }

    public DateTime? FDesiniProg { get; set; }

    public DateTime? FDesfinProg { get; set; }

    public DateTime? FCariniReal { get; set; }

    public DateTime? FCarfinReal { get; set; }

    public DateTime? FDesiniReal { get; set; }

    public DateTime? FDesfinReal { get; set; }

    public int? KmsEntrega { get; set; }

    public string? ClaveOr { get; set; }

    public string? ClaveDe { get; set; }
}
