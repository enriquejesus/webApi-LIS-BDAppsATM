using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContEjercicio
{
    public int IdContEjercicioCentrocosto { get; set; }

    public int IdEjercicio { get; set; }

    public int IdCuenta { get; set; }

    public int IdCentrocosto { get; set; }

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

    public decimal SaldoCuentaInicial { get; set; }

    public int IdEmpresa { get; set; }

    public virtual ICollection<ContEjercicioCentrocostoDet> ContEjercicioCentrocostoDets { get; set; } = new List<ContEjercicioCentrocostoDet>();

    public virtual Empresa IdEmpresaNavigation { get; set; } = null!;
}
