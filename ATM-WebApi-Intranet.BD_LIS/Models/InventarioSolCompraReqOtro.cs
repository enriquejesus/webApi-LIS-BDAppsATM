using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioSolCompraReqOtro
{
    public int IdAreasolicitud { get; set; }

    public int IdDeptosolicitud { get; set; }

    public int IdSolicitud { get; set; }

    public int IdAreaReq { get; set; }

    public int IdAlmacenReq { get; set; }

    public int IdVale { get; set; }

    public int IdInsumo { get; set; }

    public decimal Cantidad { get; set; }

    public int IdRecibio { get; set; }

    public string? IdUnidad { get; set; }

    public DateTime? FechaReq { get; set; }
}
