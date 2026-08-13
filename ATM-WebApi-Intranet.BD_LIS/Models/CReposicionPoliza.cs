using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CReposicionPoliza
{
    public int IdPoliza { get; set; }

    public int IdArea { get; set; }

    public string NoPoliza { get; set; } = null!;

    public int IdCaja { get; set; }

    public DateTime? FechaPoliza { get; set; }

    public string? IdIngreso { get; set; }

    public decimal? MontoPoliza { get; set; }

    public int? OrigenRecurso { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NumPoliza { get; set; }

    public int? Liquidaciones { get; set; }

    public int? Anticipos { get; set; }

    public int? Gtosvarios { get; set; }

    public int? Pagares { get; set; }

    public int ModuloRecupera { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int? GastosTlocal { get; set; }

    public string Estatus { get; set; } = null!;

    public int IdReposicionTipo { get; set; }

    public decimal MontoFondo { get; set; }

    public decimal MontoRecuperar { get; set; }

    public decimal MontoEfectivo { get; set; }

    public decimal MontoDiferencia { get; set; }

    public string? UsuarioCancela { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public virtual CCaja IdCajaNavigation { get; set; } = null!;

    public virtual CReposicionTipo IdReposicionTipoNavigation { get; set; } = null!;
}
