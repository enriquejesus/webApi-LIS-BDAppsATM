using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LisTmpInvkardexEncabezadoPeriodo
{
    public short Spid { get; set; }

    public int Id { get; set; }

    public string Periodo { get; set; } = null!;

    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Consignacion { get; set; }

    public short? EstatusAlmacenPeriodo { get; set; }

    public decimal? CantidadInicio { get; set; }

    public double? CostoInicio { get; set; }

    public decimal? CantEntradas { get; set; }

    public decimal? CantSalidas { get; set; }

    public decimal? CantidadInsumo { get; set; }

    public double? Precio { get; set; }

    public decimal? Costomesant { get; set; }

    public decimal? Cantmesant { get; set; }

    public decimal? Cantentmesant { get; set; }

    public decimal? Cantsalmesant { get; set; }

    public byte? IndMovs { get; set; }
}
