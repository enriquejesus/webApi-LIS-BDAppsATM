using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoPuntaje
{
    public int IdArea { get; set; }

    public int Renglon { get; set; }

    public int TipoPuntaje { get; set; }

    public int IdTipoRuta { get; set; }

    public int IdRuta { get; set; }

    public string Combina { get; set; } = null!;

    public int IdTipoUnidadMotriz { get; set; }

    public int? IdCategoria { get; set; }

    public int? IdTipoViaje { get; set; }

    public decimal Puntaje { get; set; }
}
