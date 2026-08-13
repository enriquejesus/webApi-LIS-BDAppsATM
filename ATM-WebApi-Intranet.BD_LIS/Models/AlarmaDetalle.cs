using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AlarmaDetalle
{
    public string Filtro { get; set; } = null!;

    public string Valor { get; set; } = null!;

    public int IdAlarmaUsuario { get; set; }

    public int IdAlarmaFiltro { get; set; }

    public virtual AlarmaFiltro IdAlarmaFiltroNavigation { get; set; } = null!;

    public virtual AlarmaUsuario IdAlarmaUsuarioNavigation { get; set; } = null!;
}
