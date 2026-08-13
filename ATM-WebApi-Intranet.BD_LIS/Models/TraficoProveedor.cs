using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoProveedor
{
    public int IdProveedor { get; set; }

    public string Nombre { get; set; } = null!;

    public int? Consecutivo { get; set; }

    public int IdPlaza { get; set; }

    public decimal? IvaProveedor { get; set; }

    public string? ControlaFolio { get; set; }

    public int? Conceptractor { get; set; }

    public int? Concepthermo1 { get; set; }

    public int? Concepthermo2 { get; set; }

    public int? IdAlmacen { get; set; }

    public string? Almacen { get; set; }

    public decimal? PrecioComb { get; set; }

    public int? IdArealmacencomb { get; set; }

    public decimal? CostoNova { get; set; }

    public decimal? CostoMagna { get; set; }

    public decimal? CostoPremium { get; set; }

    public decimal? CostoGas { get; set; }

    public decimal? CostoDisel { get; set; }

    public decimal? CostoDieselsin { get; set; }

    public int? IdAreafacturacion { get; set; }

    public int IdIva { get; set; }

    public int IdCompania { get; set; }

    public int IdGasProv { get; set; }

    public int ConvenioEdenred { get; set; }

    public string CodigoAfiliado { get; set; } = null!;

    public string? RequiereKilometraje { get; set; }

    public int? IdTipoCombustible1 { get; set; }

    public string? IdInsumo1 { get; set; }

    public string? IdTractor1 { get; set; }

    public string? IdRemolque1 { get; set; }

    public string? IdRemolque2 { get; set; }

    public string? Almacen2 { get; set; }

    public int? IdAlmacen2 { get; set; }

    public int? IdArealmacencomb2 { get; set; }

    public int? IdTipoCombustible2 { get; set; }

    public string? IdInsumo2 { get; set; }

    public string? IdTractor2 { get; set; }

    public string? IdRemolque3 { get; set; }

    public string? IdRemolque4 { get; set; }

    public decimal? PrecioLtoUrea { get; set; }

    public int? RegistrarOrsan { get; set; }

    public int? IdProveedorElectronico { get; set; }

    public int? IdTipoMoneda { get; set; }

    public string? IdEnergex { get; set; }

    public int? IdAlmacenAutoconsumo { get; set; }

    public virtual Companium IdCompaniaNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum? IdTipoMonedaNavigation { get; set; }

    public virtual ICollection<TraficoCombFact> TraficoCombFacts { get; set; } = new List<TraficoCombFact>();

    public virtual ICollection<TraficoCombustibleest> TraficoCombustibleests { get; set; } = new List<TraficoCombustibleest>();

    public virtual ICollection<TraficoCombustible> TraficoCombustibles { get; set; } = new List<TraficoCombustible>();

    public virtual ICollection<TraficoConvenioCombustible> TraficoConvenioCombustibles { get; set; } = new List<TraficoConvenioCombustible>();
}
