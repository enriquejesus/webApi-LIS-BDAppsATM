using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRegReseteo
{
    public int IdReseteo { get; set; }

    public int IdArea { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime FechaReseteo { get; set; }

    public string IdUnidad { get; set; } = null!;

    public int IdOperador { get; set; }

    public int KmsActuales { get; set; }

    public int KmsRecorridos { get; set; }

    public decimal CombCargado { get; set; }

    public decimal Rendimiento { get; set; }

    public decimal CombConsumido { get; set; }

    public int DifComb { get; set; }

    public int DifKms { get; set; }

    public decimal DifCombPorc { get; set; }

    public int KmsRecorRes { get; set; }

    public decimal RendimientoRes { get; set; }

    public decimal RendResManejo { get; set; }

    public decimal PorcBaja { get; set; }

    public int DieselBaja { get; set; }

    public string Recorrido { get; set; } = null!;

    public string Tonelaje { get; set; } = null!;

    public decimal TotalTons { get; set; }

    public int NoLiquidacion { get; set; }

    public decimal CombEfectivo { get; set; }

    public int Folio { get; set; }

    public decimal TotalComb { get; set; }

    public decimal PorcCargaMotor { get; set; }

    public TimeOnly HrsBaja { get; set; }

    public decimal PorcCtrlCrucero { get; set; }

    public decimal PorcUltCambio { get; set; }

    public decimal PorcVelMax { get; set; }

    public decimal RegimenConsumo { get; set; }

    public decimal LtsUrea { get; set; }

    public string ObservacionRendimiento { get; set; } = null!;

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual PersonalPersonal IdOperadorNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;
}
