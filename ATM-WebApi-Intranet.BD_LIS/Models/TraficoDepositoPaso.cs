using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoDepositoPaso
{
    public int IdArea { get; set; }

    public int IdDeposito { get; set; }

    public DateTime? FechaDeposito { get; set; }

    public string? Referencia { get; set; }

    public int IdCliente { get; set; }

    public decimal MontoDeposito { get; set; }

    public int IdTipoMoneda { get; set; }

    public decimal? TipoCambio { get; set; }

    public int? IdBanco { get; set; }

    public int Estatus { get; set; }
}
