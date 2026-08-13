using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespConvenioAnticipodet
{
    public int IdConvanticipo { get; set; }

    public int Consecutivo { get; set; }

    public int Minimo { get; set; }

    public int Maximo { get; set; }

    public int IdFormula { get; set; }

    public int IdConcepto { get; set; }

    public decimal Factor { get; set; }

    public int IdPlaza { get; set; }

    public virtual TraficoConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual DespConvenioAnticipo IdConvanticipoNavigation { get; set; } = null!;

    public virtual GeneralFormula IdFormulaNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;
}
