using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoPeriodo
{
    public int IdBanco { get; set; }

    public int IdPeriodo { get; set; }

    public decimal? SaldoInicial { get; set; }

    public decimal? SaldoFinal { get; set; }

    public int? NumCheques { get; set; }

    public int? NumTransferencias { get; set; }

    public int? NumMovtos { get; set; }

    public decimal? TCambioInicial { get; set; }

    public decimal? TCambioFinal { get; set; }

    public DateTime? FInicial { get; set; }

    public DateTime? FFinal { get; set; }

    public string? StatusPeriodo { get; set; }

    public decimal? SaldoPesos { get; set; }
}
