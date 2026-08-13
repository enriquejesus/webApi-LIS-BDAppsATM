using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsFacturadet
{
    public int IdFactconsdet { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    public string DescProducto { get; set; } = null!;

    public decimal PesoCapturado { get; set; }

    public decimal Largo { get; set; }

    public decimal Ancho { get; set; }

    public decimal PesoABase { get; set; }

    public decimal Altura { get; set; }

    public int Valuacion { get; set; }

    public int Embalaje { get; set; }

    public int IdFacturacons { get; set; }

    public int IdUnidadMedidaPeso { get; set; }

    public int IdUnidadMedidaVolumen { get; set; }

    public decimal VolumenABase { get; set; }

    public decimal? PesoValuacion { get; set; }

    public int IdUnidadMedidaBase { get; set; }

    public int Consecutivo { get; set; }

    public decimal PesoCargable { get; set; }

    public string House { get; set; } = null!;

    public decimal ValorFactura { get; set; }

    public virtual TipoEmbalaje EmbalajeNavigation { get; set; } = null!;

    public virtual ConsFactura IdFacturaconsNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaBaseNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaPesoNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaVolumenNavigation { get; set; } = null!;
}
