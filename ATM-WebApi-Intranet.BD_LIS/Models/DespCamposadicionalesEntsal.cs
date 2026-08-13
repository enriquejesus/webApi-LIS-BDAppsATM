using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespCamposadicionalesEntsal
{
    public int IdConsecutivo { get; set; }

    public string Etiqueta { get; set; } = null!;

    public string? Observaciones { get; set; }

    public string Tipo { get; set; } = null!;

    public int IdTipoOperacion { get; set; }

    public virtual DespTipooperacion IdTipoOperacionNavigation { get; set; } = null!;
}
