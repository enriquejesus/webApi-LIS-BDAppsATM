using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoCursoinstitucion
{
    public int IdCursoinstitucion { get; set; }

    public string? Nombre { get; set; }

    public int IdEstatus { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual GeneralEstatus IdEstatusNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual ICollection<RhoCurso> RhoCursos { get; set; } = new List<RhoCurso>();
}
