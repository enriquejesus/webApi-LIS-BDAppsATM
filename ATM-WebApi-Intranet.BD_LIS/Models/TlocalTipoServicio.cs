using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalTipoServicio
{
    public int IdTipoServicio { get; set; }

    public string Descripcion { get; set; } = null!;

    public string NombreCorto { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public string IdModifico { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public DateTime FechaModifico { get; set; }

    public string Tipo { get; set; } = null!;

    public string IdModulo { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;
}
