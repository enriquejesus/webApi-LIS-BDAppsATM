using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LlantasMvto
{
    public string IdUnidad { get; set; } = null!;

    public string NoEconomico { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public DateTime Hora { get; set; }

    public int? PosicionAnterior { get; set; }

    public string TipoMvto { get; set; } = null!;

    public decimal Profundidad { get; set; }

    public string? TipoProfundidad { get; set; }

    public int? IdCausa { get; set; }

    public decimal? Costo { get; set; }

    public int? IdFalla { get; set; }

    public string? Destino { get; set; }

    public string? Estado { get; set; }

    public int? IdOperador { get; set; }

    public int? Renovados { get; set; }

    public int? Kms { get; set; }

    public int IdCondicion { get; set; }

    public string? IdIngreso { get; set; }

    public int? IdArea { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public virtual LlantasCondicione IdCondicionNavigation { get; set; } = null!;

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;

    public virtual LlantasMontDesmont? LlantasMontDesmont { get; set; }

    public virtual Llanta NoEconomicoNavigation { get; set; } = null!;
}
