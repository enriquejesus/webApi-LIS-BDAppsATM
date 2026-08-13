using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConceptocalculado
{
    public int IdArea { get; set; }

    public int IdConcepto { get; set; }

    public int TipoCalculo { get; set; }

    public decimal Periodo { get; set; }

    public decimal Factor { get; set; }

    public int HabilitaConcepto { get; set; }

    public int IdConceptosustraer { get; set; }

    public virtual TraficoConcepto IdConceptoNavigation { get; set; } = null!;
}
