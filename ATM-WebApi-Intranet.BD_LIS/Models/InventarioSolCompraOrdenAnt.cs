using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioSolCompraOrdenAnt
{
    public int IdAreasolicitud { get; set; }

    public int IdDeptosolicitud { get; set; }

    public int IdSolicitud { get; set; }

    public int IdSolicitudOld { get; set; }

    public int ConsecutivoOld { get; set; }

    public string? IdInsumo { get; set; }

    public decimal? Cantidad { get; set; }

    public string? IdUnidad { get; set; }

    public int? IdAreaOrden { get; set; }

    public int? Orden { get; set; }

    public int? IdAreaOrdenAnt { get; set; }

    public int? OrdenAnt { get; set; }
}
