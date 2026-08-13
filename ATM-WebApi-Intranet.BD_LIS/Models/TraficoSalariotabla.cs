using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSalariotabla
{
    public int IdSalario { get; set; }

    public int Renglon { get; set; }

    public int? Tipo { get; set; }

    public int IdConfiguracionviaje { get; set; }

    public int IdArea { get; set; }

    public decimal Minimo { get; set; }

    public decimal Maximo { get; set; }

    public int IdTipoUnidadMotriz { get; set; }

    public decimal SalarioC { get; set; }

    public decimal SalarioV { get; set; }

    public decimal SalarioFijo { get; set; }

    public decimal SalarioFijoC { get; set; }

    public decimal SalarioFijoV { get; set; }

    public virtual TraficoSalario IdSalarioNavigation { get; set; } = null!;
}
