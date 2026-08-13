using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoIncentivoKm
{
    public int IdArea { get; set; }

    public int IdIncentivoKms { get; set; }

    public int KmsEsperado { get; set; }

    public string TipoIncentivo { get; set; } = null!;

    public decimal MontoIncentivo { get; set; }

    public int? KmsMax { get; set; }

    public int? IdCategoria { get; set; }

    public decimal MontoAcumulado { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual ICollection<TraficoRenglonIncentivoKm> TraficoRenglonIncentivoKms { get; set; } = new List<TraficoRenglonIncentivoKm>();
}
