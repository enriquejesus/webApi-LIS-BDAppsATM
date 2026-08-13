using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SimRequisicionRenglon
{
    public decimal IdArea { get; set; }

    public string IdRequisicion { get; set; } = null!;

    public decimal IdFolio { get; set; }

    public decimal IdDepto { get; set; }

    public decimal? CantidadSolicitada { get; set; }

    public string? StatusInsumo { get; set; }

    public decimal? CodeCombinationId { get; set; }

    public decimal? PoHrLocationId { get; set; }

    public string? DescripcionInsumo { get; set; }

    public string? IdInsumo { get; set; }

    public decimal? ItemId { get; set; }

    public int? CantidadRecibida { get; set; }

    public decimal? ClaveFabrica { get; set; }
}
