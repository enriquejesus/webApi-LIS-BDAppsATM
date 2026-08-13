using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SimRequisicion
{
    public decimal IdArea { get; set; }

    public string IdRequisicion { get; set; } = null!;

    public decimal IdDepto { get; set; }

    public DateTime? Fecha { get; set; }

    public decimal? IdSolicito { get; set; }

    public decimal? IdAutorizo { get; set; }

    public string? IdIngreso { get; set; }

    public string? Estado { get; set; }

    public decimal? TipoGasto { get; set; }

    public string? TipoRequisicion { get; set; }

    public string? Stock { get; set; }

    public string? NombreDepto { get; set; }

    public string? Observaciones { get; set; }

    public decimal? EdoDoc { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public string? Idcr1 { get; set; }

    public string? Idcr2 { get; set; }

    public string? Idcr3 { get; set; }

    public string? Idcr4 { get; set; }

    public string? Idcr5 { get; set; }

    public string? Idcr6 { get; set; }

    public decimal? TipoCargo { get; set; }

    public decimal? CodeCombinationId { get; set; }

    public decimal? PoLocationDepto { get; set; }

    public decimal? EmployeeId { get; set; }

    public string? EmployeeNum { get; set; }

    public string? NombreIngreso { get; set; }

    public decimal? IdAlmacenCargo { get; set; }

    public string? Origen { get; set; }

    public decimal? IdValeOrigen { get; set; }

    public string? Segment12 { get; set; }

    public string? Segment13 { get; set; }

    public string? Segment14 { get; set; }

    public string? Segment15 { get; set; }

    public decimal? CategoryId { get; set; }

    public decimal? LineTypeId { get; set; }

    public decimal? IdAreaDestino { get; set; }

    public decimal? PoOrgId { get; set; }

    public decimal? AccrualId { get; set; }
}
