using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoProductoFaltante
{
    public int IdFaltante { get; set; }

    public int? IdAreaguia { get; set; }

    public int? NoGuia { get; set; }

    public string? NumFaltante { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdCliente { get; set; }

    public int? IdPersonal { get; set; }

    public int? IdPrestamo { get; set; }

    public int? Prestamo { get; set; }

    public decimal? Ltscargados { get; set; }

    public decimal? Ltsdescargados { get; set; }

    public decimal? Ltsfaltantes { get; set; }

    public decimal? PrecioPemex { get; set; }

    public decimal? MontoFaltante { get; set; }

    public decimal? Ltstolerancia { get; set; }

    public decimal FactorTolerancia { get; set; }

    public decimal MontoPenalizacion { get; set; }

    public decimal? Ltsdescuento { get; set; }

    public decimal? Pesobrutocarga { get; set; }

    public decimal? Pesobrutodescarga { get; set; }

    public decimal? Pesonetocarga { get; set; }

    public decimal? Pesonetodescarga { get; set; }

    public int? IdAreaCaptura { get; set; }

    public int? IdConceptoPrestamo { get; set; }

    public decimal? FaltanteCp { get; set; }

    public decimal? GenerarPrestamo { get; set; }

    public decimal? PesoTaraCarga { get; set; }

    public decimal? PesoTaraDescarga { get; set; }

    public decimal? Penalizacion { get; set; }

    public decimal? PesoCarga { get; set; }

    public decimal? PesoDescarga { get; set; }

    public decimal? Faltante { get; set; }

    public decimal? PesoDescuento { get; set; }

    public decimal? PrecioDescuento { get; set; }

    public int? IdConfToleranciaCalculo { get; set; }

    public int? IdConfToleranciaTipo { get; set; }

    public int? IdProducto { get; set; }

    public int? Consecutivo { get; set; }
}
