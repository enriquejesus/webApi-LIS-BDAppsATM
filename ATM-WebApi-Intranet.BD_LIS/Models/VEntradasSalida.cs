using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VEntradasSalida
{
    public DateTime FechaRegistro { get; set; }

    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public string TipoDoc { get; set; } = null!;

    public int Tipo { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public string? EstadoInsumo { get; set; }

    public int? Consignacion { get; set; }

    public string? NoEconomico { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? CantidadInsumo { get; set; }

    public decimal? Precio { get; set; }

    public int? EdoDoc { get; set; }

    public DateTime? FechaDoc { get; set; }

    public DateTime? FechaAceptacion { get; set; }

    public decimal? CantidadFin { get; set; }

    public decimal? PromedioFin { get; set; }

    public string UnidadMedida { get; set; } = null!;

    public string? ClaveFabrica { get; set; }

    public int Movimientos { get; set; }

    public string? FolioRef { get; set; }

    public int? Areadest { get; set; }

    public int IdConcepto { get; set; }

    public string? IdUnidad { get; set; }

    public int? IdProveedor { get; set; }

    public string? NombreProveedor { get; set; }

    public DateTime? FechaFactura { get; set; }

    public string? IdFactura { get; set; }

    public int ConsecutivoInsumo { get; set; }
}
