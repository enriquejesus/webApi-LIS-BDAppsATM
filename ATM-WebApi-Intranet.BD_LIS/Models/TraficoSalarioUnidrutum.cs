using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSalarioUnidrutum
{
    public string Combina { get; set; } = null!;

    public int IdSalario { get; set; }

    public decimal SalarioCargado { get; set; }

    public int Renglon { get; set; }

    public decimal SalarioVacio { get; set; }

    public int IdArea { get; set; }

    public int IdTipoRuta { get; set; }

    public decimal? SalarioFijo { get; set; }

    public int IdRuta { get; set; }

    public int IdTipoUnidadMotriz { get; set; }

    public decimal? SalarioFijoC { get; set; }

    public decimal? SalarioFijoV { get; set; }

    public int? IdRemolque1 { get; set; }

    public int IdConfiguracionviaje { get; set; }

    public decimal? SalarioVacioAnt { get; set; }

    public decimal? SalarioCargadoAnt { get; set; }

    public decimal? SalarioFijoVAnt { get; set; }

    public decimal? SalarioFijoCAnt { get; set; }

    public DateTime? FechaAplicacion { get; set; }

    public decimal Comision6m { get; set; }

    public decimal Comision1a { get; set; }

    public decimal Comision2a { get; set; }

    public decimal Comision3a { get; set; }

    public decimal Comision3m { get; set; }

    public decimal SalarioFijoT { get; set; }

    public virtual TraficoConfiguracionviaje IdConfiguracionviajeNavigation { get; set; } = null!;

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;

    public virtual TraficoSalario IdSalarioNavigation { get; set; } = null!;
}
