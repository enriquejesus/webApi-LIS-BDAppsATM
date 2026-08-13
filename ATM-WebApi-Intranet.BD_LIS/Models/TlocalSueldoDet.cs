using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalSueldoDet
{
    public int IdTipoSueldo { get; set; }

    public int IdTipoMovimiento { get; set; }

    public decimal Percepcion1 { get; set; }

    public decimal Percepcion2 { get; set; }

    public decimal Percepcion3 { get; set; }

    public decimal Percepcion4 { get; set; }

    public decimal Percepcion5 { get; set; }

    public int MovEquivale { get; set; }

    public virtual TlocalTipomov IdTipoMovimientoNavigation { get; set; } = null!;

    public virtual TlocalSueldo IdTipoSueldoNavigation { get; set; } = null!;
}
