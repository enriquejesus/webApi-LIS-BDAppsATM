using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GerencialPresupuesto
{
    public DateTime FechaPeriodo { get; set; }

    public int AnioPresupuesto { get; set; }

    public int IdArea { get; set; }

    public int IdGerencialIndicador { get; set; }

    public int IdGpocliente { get; set; }

    public decimal? MontoPeriodo { get; set; }

    public int IdConfiguracionviaje { get; set; }

    public int IdTipoRuta { get; set; }

    public string IdUnidad { get; set; } = null!;

    public int AreaCobranza { get; set; }

    public int ServicioMtto { get; set; }

    public int TipoArmado { get; set; }

    public int Grupogastos { get; set; }

    public int MarcaLlanta { get; set; }

    public int TipoLlanta { get; set; }
}
