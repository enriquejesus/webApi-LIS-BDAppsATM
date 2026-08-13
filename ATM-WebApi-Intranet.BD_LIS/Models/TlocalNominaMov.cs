using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalNominaMov
{
    public int IdNomina { get; set; }

    public int IdPersonal { get; set; }

    public decimal Percepcion { get; set; }

    public decimal ConceptosFavor { get; set; }

    public decimal ConceptosContra { get; set; }

    public decimal Total { get; set; }

    public int IdTipoSueldo { get; set; }

    public int TipoPago { get; set; }

    public decimal MontoMovtos { get; set; }

    public decimal SueldoXDia { get; set; }

    public decimal SueldoMinDia { get; set; }

    public int NumDias { get; set; }

    public int? NoLiquidacion { get; set; }

    public int? IdAreaLiq { get; set; }

    public virtual TlocalNomina IdNominaNavigation { get; set; } = null!;

    public virtual TlocalSueldo IdTipoSueldoNavigation { get; set; } = null!;

    public virtual ICollection<TlocalMovimiento> TlocalMovimientos { get; set; } = new List<TlocalMovimiento>();
}
