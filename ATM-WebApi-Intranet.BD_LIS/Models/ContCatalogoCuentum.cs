using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCatalogoCuentum
{
    public int IdEstructuraCuenta { get; set; }

    public int? TipoSaldoInicial { get; set; }

    public int IdRangoCuenta { get; set; }

    public int NumNivel { get; set; }

    public int TotalCtas { get; set; }

    public int AlcanceNivel { get; set; }

    public int IdCentroCosto { get; set; }

    public int Natcuenta { get; set; }

    public int? Natsaldo { get; set; }

    public decimal Cargo1 { get; set; }

    public decimal Cargo2 { get; set; }

    public decimal Cargo3 { get; set; }

    public decimal Cargo4 { get; set; }

    public decimal Cargo5 { get; set; }

    public decimal Cargo6 { get; set; }

    public decimal Cargo7 { get; set; }

    public decimal Cargo8 { get; set; }

    public decimal Cargo9 { get; set; }

    public decimal Cargo10 { get; set; }

    public decimal Cargo11 { get; set; }

    public decimal Cargo12 { get; set; }

    public decimal Cargo13 { get; set; }

    public decimal Abono1 { get; set; }

    public decimal Abono2 { get; set; }

    public decimal Abono3 { get; set; }

    public decimal Abono4 { get; set; }

    public decimal Abono5 { get; set; }

    public decimal Abono6 { get; set; }

    public decimal Abono7 { get; set; }

    public decimal Abono8 { get; set; }

    public decimal Abono9 { get; set; }

    public decimal Abono10 { get; set; }

    public decimal Abono11 { get; set; }

    public decimal Abono12 { get; set; }

    public decimal Abono13 { get; set; }

    public decimal? SaldoCuentaInicial { get; set; }

    public DateTime? FechaAlta { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public string? Organizacion { get; set; }

    public string Area { get; set; } = null!;

    public string? Depto { get; set; }

    public string Cuenta { get; set; } = null!;

    public string Subcuenta { get; set; } = null!;

    public string Auxiliar1 { get; set; } = null!;

    public string Auxiliar2 { get; set; } = null!;

    public string Auxiliar3 { get; set; } = null!;

    public string Auxiliar4 { get; set; } = null!;

    public string Auxiliar5 { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? DescripCorta { get; set; }

    public string? IdUsuarioAlta { get; set; }

    public string? IdUsuarioModificacion { get; set; }

    public string? CtaMayor { get; set; }

    public string? DeudorAcreedor { get; set; }

    public string? EstatusCuenta { get; set; }

    public string? ManejaDeptos { get; set; }

    public string? UltimoNivel { get; set; }

    public int? TipoCentroCosto { get; set; }

    public string? IdUnidad { get; set; }

    public int ManejaCentroCosto { get; set; }

    public string? DescripcionDlls { get; set; }

    public string? DescripCortaDlls { get; set; }

    public virtual ICollection<ContEjercicioCuentum> ContEjercicioCuenta { get; set; } = new List<ContEjercicioCuentum>();

    public virtual ContCentroCosto IdCentroCostoNavigation { get; set; } = null!;

    public virtual ContCatalogoRangoCuentum IdRangoCuentaNavigation { get; set; } = null!;
}
