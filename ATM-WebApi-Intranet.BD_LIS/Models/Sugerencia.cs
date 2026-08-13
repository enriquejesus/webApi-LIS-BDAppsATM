using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Sugerencia
{
    public int IdSugerencia { get; set; }

    public string Descripcion1 { get; set; } = null!;

    public string Descripcion2 { get; set; } = null!;

    public string Descripcion3 { get; set; } = null!;

    public int IdEmpresa { get; set; }

    public int IdUsuario { get; set; }

    public int IdEstatus { get; set; }

    public DateTime FechaIngreso { get; set; }

    public virtual SugerenciaEstatus IdEstatusNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
