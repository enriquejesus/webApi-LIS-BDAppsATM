using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioRecepcionDetConciliacion
{
    public int IdUnico { get; set; }

    public int IdAreaRecepcion { get; set; }

    public int IdAlmacenRecepcion { get; set; }

    public int IdValeRecepcion { get; set; }

    public int IdAreaSalida { get; set; }

    public int IdAlmacenSalida { get; set; }

    public int IdValeSalida { get; set; }

    public string IdInsumo { get; set; } = null!;

    public decimal? CantidadBase { get; set; }

    public decimal? CantidadConciliada { get; set; }

    public virtual ComprasInsumo IdInsumoNavigation { get; set; } = null!;

    public virtual InventarioSalidasDir InventarioSalidasDir { get; set; } = null!;
}
