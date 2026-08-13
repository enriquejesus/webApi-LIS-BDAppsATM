using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioAlmacen
{
    public int TipoValuacion { get; set; }

    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int Consignacion { get; set; }

    public int? IdArticulo { get; set; }

    public int? IdFamilia { get; set; }

    public int? IdSubfamilia { get; set; }

    public int? Obsoleto { get; set; }

    public DateTime? FechaEntrada { get; set; }

    public DateTime? FechaSalida { get; set; }

    public DateTime? FechaEstandar { get; set; }

    public DateTime? FechaUltimaCompra { get; set; }

    public decimal CantidadInsumo { get; set; }

    public decimal Precio { get; set; }

    public decimal? CantidadMinima { get; set; }

    public decimal? CantidadMaxima { get; set; }

    public decimal? Reorden { get; set; }

    public decimal Conteo1 { get; set; }

    public decimal Conteo2 { get; set; }

    public decimal Conteo3 { get; set; }

    public decimal CantFisica { get; set; }

    public decimal? CostoEstandar { get; set; }

    public decimal? CostoEstandarSig { get; set; }

    public decimal? CostoUltimaCompra { get; set; }

    public decimal CantEntradas { get; set; }

    public decimal CantSalidas { get; set; }

    public decimal CantidadInicio { get; set; }

    public decimal CostoInicio { get; set; }

    public decimal UltimaCompraInicio { get; set; }

    public decimal? Cantmesant { get; set; }

    public decimal? Cantentmesant { get; set; }

    public decimal? Cantsalmesant { get; set; }

    public decimal? Costomesant { get; set; }

    public decimal? Ultimacompramesant { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string? Posicion { get; set; }

    public string EstadoInsumo { get; set; } = null!;

    public string? Bloqueado { get; set; }

    public string? StatusInv { get; set; }

    public int ConteoFisico { get; set; }

    public DateTime? FechaSalidaParaRotacion { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int ExistenciaGarantia { get; set; }

    public string BloqueadoPreConteo { get; set; } = null!;

    public virtual ICollection<AreasServicioComponenteInsumo> AreasServicioComponenteInsumos { get; set; } = new List<AreasServicioComponenteInsumo>();

    public virtual ComprasInsumo IdInsumoNavigation { get; set; } = null!;

    public virtual ICollection<InventarioAjusteListaDet> InventarioAjusteListaDets { get; set; } = new List<InventarioAjusteListaDet>();
}
