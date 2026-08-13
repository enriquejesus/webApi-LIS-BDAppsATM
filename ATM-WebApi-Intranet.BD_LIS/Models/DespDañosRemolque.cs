using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespDañosRemolque
{
    public int IdDañosRemolques { get; set; }

    public string IdLinea { get; set; } = null!;

    public string IdRemolque { get; set; } = null!;

    public int IdPlaza { get; set; }

    public int IdRegistro { get; set; }

    public int NumRemolque { get; set; }

    public string PropioAmericano { get; set; } = null!;

    public string TipoEntSal { get; set; } = null!;

    public int? FocosFundidos { get; set; }

    public int? FocosFaltantes { get; set; }

    public int? LlantasTronadas { get; set; }

    public int? LlantasAlambres { get; set; }

    public int? LlantasFrenadas { get; set; }

    public int? LlantasPonchadas { get; set; }

    public int? LlantasCambiadas { get; set; }

    public int? MiscelaneosManitas { get; set; }

    public int? MiscelaneosRotachambre { get; set; }

    public int? MiscelaneosZoqueteras { get; set; }

    public int? MiscelaneosManivela { get; set; }

    public int? MiscelaneosFugaAire { get; set; }

    public int? MiscelaneosBolsas { get; set; }

    public int? MiscelaneosTallones { get; set; }

    public string? Comentarios { get; set; }

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;

    public virtual DespRegistroEntsal IdRegistroNavigation { get; set; } = null!;
}
