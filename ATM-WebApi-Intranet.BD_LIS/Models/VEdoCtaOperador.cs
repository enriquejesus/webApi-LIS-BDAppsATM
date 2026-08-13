using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VEdoCtaOperador
{
    public int? Operador { get; set; }

    public DateTime? Fecha { get; set; }

    public int Documento { get; set; }

    public string? Tipo { get; set; }

    public int? IdTipo { get; set; }

    public string? Descripcion { get; set; }

    public string? AreaDoc { get; set; }

    public string? TipoDocRelacionado { get; set; }

    public int? DocRelacionado { get; set; }

    public decimal? Adeudo { get; set; }

    public decimal? Descuento { get; set; }

    public string? StatusPrestamo { get; set; }

    public string? Folio { get; set; }
}
