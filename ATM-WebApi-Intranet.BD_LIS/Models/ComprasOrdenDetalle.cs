using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasOrdenDetalle
{
    public int IdAreaOrden { get; set; }

    public int IdOrdenCompra { get; set; }

    public int Renglonorden { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int? Estatus { get; set; }

    public decimal Precio { get; set; }

    public decimal CantidadOrdenada { get; set; }

    public decimal CantidadRecibida { get; set; }

    public decimal? Descuento { get; set; }

    public DateTime? FechaEntrega { get; set; }

    public int IdAreaalmacen { get; set; }

    public int IdAlmacen { get; set; }

    public int? IdAreasolicitud { get; set; }

    public int? IdDeptosolicitud { get; set; }

    public string? Observaciones { get; set; }

    public string SegundaUm { get; set; } = null!;

    public decimal ConversionUm { get; set; }

    public int? Redondeo { get; set; }

    public int? Estado { get; set; }

    public decimal Preciofinal { get; set; }

    public int? Agrupar { get; set; }

    public string? IdTanque { get; set; }

    public decimal? CantidadCompra { get; set; }

    public decimal CantidadDevuelta { get; set; }

    public decimal Precioalmacen { get; set; }

    public int? IdAreaDestino { get; set; }

    public int? IdDeptoDestino { get; set; }

    public string? NoEconomico { get; set; }

    public int GrupoContable { get; set; }

    public string? DescripcionComodin { get; set; }

    public string UnidadMedida { get; set; } = null!;

    public decimal? CantidadCancelada { get; set; }

    public int? IdMultiEmpresaOrden { get; set; }

    public int? IdMultiEmpresaAlmacen { get; set; }

    public int? EnGarantia { get; set; }

    public virtual ComprasOrden ComprasOrden { get; set; } = null!;

    public virtual ICollection<ComprasOrdensolicitud> ComprasOrdensolicituds { get; set; } = new List<ComprasOrdensolicitud>();

    public virtual ComprasInsumo IdInsumoNavigation { get; set; } = null!;
}
