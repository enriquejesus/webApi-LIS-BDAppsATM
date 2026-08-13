using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoProducto
{
    public int IdArea { get; set; }

    public int IdPedido { get; set; }

    public int Consecutivo { get; set; }

    public int IdProducto { get; set; }

    public int IdFraccion { get; set; }

    public decimal Cantidad { get; set; }

    public int Embalaje { get; set; }

    public string DescripcionProducto { get; set; } = null!;

    public decimal Peso { get; set; }

    public decimal VolumenM3 { get; set; }

    public decimal PesoEstimado { get; set; }

    public decimal Importe { get; set; }

    public int IdPedidopk { get; set; }

    public decimal PesoBruto { get; set; }

    public decimal PesoTara { get; set; }

    public string Sku { get; set; } = null!;

    public string UnidadMedida { get; set; } = null!;

    public string Linea { get; set; } = null!;

    public string Clase { get; set; } = null!;

    public string Subclase { get; set; } = null!;

    public int NumCorrelativoCte { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdDestino { get; set; }

    public decimal? PesoKgs { get; set; }

    public string? UuidComercioExterior { get; set; }

    public bool DatosFacturacion { get; set; }

    public int? IdFraccionArancelaria { get; set; }

    public int? IdPedidoUbicacion { get; set; }

    public int? IdTipoMateria { get; set; }

    public string? DescripcionTipoMateria { get; set; }

    public virtual ICollection<DespPedidoPedimento> DespPedidoPedimentos { get; set; } = new List<DespPedidoPedimento>();

    public virtual DespPedido IdPedidopkNavigation { get; set; } = null!;

    public virtual TraficoProducto TraficoProducto { get; set; } = null!;
}
