using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoInterfase
{
    public int IdMovimiento { get; set; }

    public int Renglon { get; set; }

    public int? TipoDoc { get; set; }

    public int? IdAreadoc { get; set; }

    public int? IdDoc { get; set; }

    public decimal? MontoDeposito { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? NomInterfase { get; set; }

    public virtual BancoMovimiento IdMovimientoNavigation { get; set; } = null!;
}
