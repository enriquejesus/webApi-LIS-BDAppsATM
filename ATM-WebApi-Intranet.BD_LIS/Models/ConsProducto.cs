using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsProducto
{
    public int IdProducto { get; set; }

    public decimal Largo { get; set; }

    public decimal Ancho { get; set; }

    public decimal Altura { get; set; }

    public decimal Peso { get; set; }

    public int IdUnidadMedidaPeso { get; set; }

    public int IdUnidadMedidaVolumen { get; set; }

    public virtual ICollection<ConsTarifaforaneodetProducto> ConsTarifaforaneodetProductos { get; set; } = new List<ConsTarifaforaneodetProducto>();

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaPesoNavigation { get; set; } = null!;

    public virtual UnidadMedidum IdUnidadMedidaVolumenNavigation { get; set; } = null!;
}
