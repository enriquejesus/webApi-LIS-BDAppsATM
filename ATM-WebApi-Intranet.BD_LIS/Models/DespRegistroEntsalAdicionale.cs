using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRegistroEntsalAdicionale
{
    public int IdConsecutivo { get; set; }

    public int IdRegistro { get; set; }

    public string Etiqueta { get; set; } = null!;

    public string? Observaciones { get; set; }

    public string Tipo { get; set; } = null!;

    public int IdTipoOperacion { get; set; }

    public virtual DespRegistroEntsal IdRegistroNavigation { get; set; } = null!;
}
