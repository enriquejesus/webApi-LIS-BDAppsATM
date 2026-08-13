using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoConfigguium
{
    public int IdConfigguia { get; set; }

    public int IdArea { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal TipoCambio { get; set; }

    public decimal? ValorUnitario { get; set; }

    public decimal? ConvenidoTonelada { get; set; }

    public decimal Flete { get; set; }

    public decimal Seguro { get; set; }

    public decimal Maniobras { get; set; }

    public decimal Autopistas { get; set; }

    public decimal Otros { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Iva { get; set; }

    public decimal? CobroViajeKms { get; set; }

    public string? ValorDeclarado { get; set; }

    public string TipoCobro { get; set; } = null!;

    public string TipoPago { get; set; } = null!;

    public string? NoRemision { get; set; }

    public string IdIngreso { get; set; } = null!;

    public int? KmsConvenio { get; set; }

    public string? Zona { get; set; }

    public virtual ICollection<DespPedidoConfigguiaOtro> DespPedidoConfigguiaOtros { get; set; } = new List<DespPedidoConfigguiaOtro>();

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();
}
