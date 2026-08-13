using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioPoliza
{
    public decimal IdArea { get; set; }

    public decimal IdAlmacen { get; set; }

    public decimal IdRegistro { get; set; }

    public decimal IdPeriodo { get; set; }

    public decimal? IdAnioPeriodo { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? CantidadInsumo { get; set; }

    public decimal? Precio { get; set; }

    public string? Descripcion { get; set; }

    public string? TipoDoc { get; set; }

    public decimal? Total { get; set; }

    public decimal? Folio { get; set; }

    public decimal? Cargo { get; set; }

    public decimal? Abono { get; set; }

    public string? SourceName { get; set; }

    public string? CategoryName { get; set; }

    public DateTime? DateCreated { get; set; }

    public string? Reference1 { get; set; }

    public string? Reference4 { get; set; }

    public string? CurrencyCode { get; set; }

    public string? Generado { get; set; }

    public decimal? FolioPolizaperiodo { get; set; }

    public string? NombreFisicopol { get; set; }

    public string? DescripConcepto { get; set; }
}
