using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoDepositosegmentado
{
    public int IdDepositosegmentado { get; set; }

    public DateTime? Fecha { get; set; }

    public int? Estatus { get; set; }

    public string? IdIngreso { get; set; }

    public string? Observaciones { get; set; }

    public int? IdMovimiento { get; set; }

    public decimal? TipoCambio { get; set; }

    public int? IdMonedaBase { get; set; }

    public int? IdTipoMoneda { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPoliza { get; set; }

    public int? IdArea { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public string? NoPolizaCancel { get; set; }

    public DateTime? FechaContabilizadoCancel { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual ICollection<BancoDepositosegmentadoDet> BancoDepositosegmentadoDets { get; set; } = new List<BancoDepositosegmentadoDet>();
}
