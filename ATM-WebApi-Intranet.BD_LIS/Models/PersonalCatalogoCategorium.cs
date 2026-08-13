using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalCatalogoCategorium
{
    public int IdCategoria { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal SalarioBase { get; set; }

    public string Periodo { get; set; } = null!;

    public int IdRiesgo { get; set; }

    public bool OperadorExterno { get; set; }

    public int? IdPuestoItx { get; set; }

    public decimal? MaxAnticipo { get; set; }

    public decimal PorcentajeComision { get; set; }

    public decimal? TipoCambioConceptos { get; set; }

    public decimal? TipoCambioPercepciones { get; set; }

    public string? FacturacionCpto { get; set; }

    public decimal? FacturacionValor { get; set; }

    public int DiasVigencia { get; set; }

    public int IdTipoNomina { get; set; }

    public string? TipoNomina { get; set; }

    public decimal? SalarioNomina { get; set; }

    public int? IdTipoViajeSfera { get; set; }

    public bool ValesKms { get; set; }

    public decimal SalarioDiarioIntegrado { get; set; }

    public virtual ICollection<MttoMontoCategorium> MttoMontoCategoria { get; set; } = new List<MttoMontoCategorium>();

    public virtual ICollection<MttoTareasCategoria> MttoTareasCategoria { get; set; } = new List<MttoTareasCategoria>();

    public virtual ICollection<PersonalCatCategoriaSueldo> PersonalCatCategoriaSueldos { get; set; } = new List<PersonalCatCategoriaSueldo>();

    public virtual ICollection<PersonalPersonal> PersonalPersonals { get; set; } = new List<PersonalPersonal>();

    public virtual ICollection<RhoCuotaExtraordinarium> RhoCuotaExtraordinaria { get; set; } = new List<RhoCuotaExtraordinarium>();

    public virtual ICollection<RhoPlancarreraCategoria> RhoPlancarreraCategoria { get; set; } = new List<RhoPlancarreraCategoria>();

    public virtual ICollection<RhoPlancarreraPersonal> RhoPlancarreraPersonals { get; set; } = new List<RhoPlancarreraPersonal>();

    public virtual TlocalCategoriaSueldo? TlocalCategoriaSueldo { get; set; }

    public virtual ICollection<PersonalRole> IdRols { get; set; } = new List<PersonalRole>();
}
