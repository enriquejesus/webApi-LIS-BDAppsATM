using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSalario
{
    public int IdArea { get; set; }

    public int IdSalario { get; set; }

    public int IdTipoRuta { get; set; }

    public decimal? Viaticos { get; set; }

    public string? TipoPagoRuta { get; set; }

    public decimal? ComisionRuta { get; set; }

    public int IdCategoria { get; set; }

    public DateTime? FechaAplicacion { get; set; }

    public decimal Monto { get; set; }

    public decimal? Porcentaje { get; set; }

    public string? AplicaAumento { get; set; }

    public string? Todo { get; set; }

    public string? OpcionUnidrem { get; set; }

    public decimal PorcViajedbloper1 { get; set; }

    public decimal PorcViajedbloper2 { get; set; }

    public string? StoredSueldoliq { get; set; }

    public decimal FactorTonelada { get; set; }

    public int? EsPagoFijo { get; set; }

    public decimal? MontoPagoFijo { get; set; }

    public int? IdTipoCalculo { get; set; }

    public int? IdTipoComision { get; set; }

    public decimal? SueldoXkm { get; set; }

    public bool? TodosTipoOperacion { get; set; }

    public int? IdTipoOperacion { get; set; }

    public decimal? BonoGarantiaDiario { get; set; }

    public decimal? SueldoGarantiaDiario { get; set; }

    public bool? ContemplaSueldoRuta { get; set; }

    public bool? AplicaProporcional { get; set; }

    public int? ViajeInicial { get; set; }

    public int? ViajeFinal { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoSalarioTipoCalculo? IdTipoCalculoNavigation { get; set; }

    public virtual TraficoTipoRutum IdTipoRutaNavigation { get; set; } = null!;

    public virtual ICollection<TraficoSalarioComisionarmado> TraficoSalarioComisionarmados { get; set; } = new List<TraficoSalarioComisionarmado>();

    public virtual ICollection<TraficoSalarioTarifaKm> TraficoSalarioTarifaKms { get; set; } = new List<TraficoSalarioTarifaKm>();

    public virtual ICollection<TraficoSalarioUnidkm> TraficoSalarioUnidkms { get; set; } = new List<TraficoSalarioUnidkm>();

    public virtual ICollection<TraficoSalarioUnidrutum> TraficoSalarioUnidruta { get; set; } = new List<TraficoSalarioUnidrutum>();

    public virtual ICollection<TraficoSalariotabla> TraficoSalariotablas { get; set; } = new List<TraficoSalariotabla>();
}
