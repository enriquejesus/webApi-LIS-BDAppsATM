using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VEdoCtaCliente
{
    public int IdCliente { get; set; }

    public string? Cliente { get; set; }

    public int IdArea { get; set; }

    public string? TipoDoc { get; set; }

    public int MostrarDoc { get; set; }

    public string FolioDocto { get; set; } = null!;

    public string FacturaRelacionada { get; set; } = null!;

    public DateTime? FechaDoc { get; set; }

    public string? FechaDeposito { get; set; }

    public string? NoCarta { get; set; }

    public DateTime? FechaVence { get; set; }

    public decimal? Cargo { get; set; }

    public decimal? Abono { get; set; }

    public decimal? CargoDlls { get; set; }

    public decimal? AbonoDlls { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaCont { get; set; }

    public decimal Saldo { get; set; }

    public decimal? TipoCambio { get; set; }

    public string? Uuid { get; set; }

    public int IdOrden { get; set; }

    public int? IdTipoMoneda { get; set; }

    public decimal? MontoBase { get; set; }
}
