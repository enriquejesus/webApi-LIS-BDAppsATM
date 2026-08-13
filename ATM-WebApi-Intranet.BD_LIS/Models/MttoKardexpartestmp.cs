using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoKardexpartestmp
{
    public string? IdUnidad { get; set; }

    public int? IdAreaunidad { get; set; }

    public int? IdDeptounidad { get; set; }

    public int? IdAreaordenmtto { get; set; }

    public int? IdOrdenmtto { get; set; }

    public string IdActividad { get; set; } = null!;

    public decimal TotalInsumos { get; set; }

    public int? IdAreaalmacen { get; set; }

    public int? IdAlmacen { get; set; }

    public int? IdValealmacen { get; set; }

    public string? IdInsumo { get; set; }

    public string? EstadoInsumo { get; set; }

    public int? Consignacion { get; set; }

    public string? NoEconomico { get; set; }

    public DateTime? FechaComprareq { get; set; }

    public decimal CantidadInsumo { get; set; }

    public decimal PrecioUnitario { get; set; }

    public int? RenglonCi { get; set; }

    public int? TipoDoc { get; set; }
}
