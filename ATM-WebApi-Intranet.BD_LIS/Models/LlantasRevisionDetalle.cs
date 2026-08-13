using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasRevisionDetalle
{
    public int IdRevision { get; set; }

    public int Posicion { get; set; }

    public string NoEconomico { get; set; } = null!;

    public decimal ProfLlanta { get; set; }

    public decimal ProfRevision { get; set; }

    public int KmsLlanta { get; set; }

    public int KmsRevision { get; set; }

    public int IdCondicion { get; set; }

    public string Observaciones { get; set; } = null!;

    public int Renovados { get; set; }

    public virtual LlantasCondicione IdCondicionNavigation { get; set; } = null!;

    public virtual LlantasRevision IdRevisionNavigation { get; set; } = null!;

    public virtual Llanta NoEconomicoNavigation { get; set; } = null!;
}
