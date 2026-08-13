using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoCurso
{
    public int IdCurso { get; set; }

    public int IdTipo { get; set; }

    public string? Nombre { get; set; }

    public int IdInstitucion { get; set; }

    public byte Recurrencia { get; set; }

    public decimal Duracion { get; set; }

    public decimal Costo { get; set; }

    public string? Direccion { get; set; }

    public int IdEstatus { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual GeneralEstatus IdEstatusNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual RhoCursoinstitucion IdInstitucionNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual RhoCursotipo IdTipoNavigation { get; set; } = null!;

    public virtual ICollection<RhoPlancarreraDetalle> RhoPlancarreraDetalles { get; set; } = new List<RhoPlancarreraDetalle>();

    public virtual ICollection<RhoPlancarreraPersonal> RhoPlancarreraPersonals { get; set; } = new List<RhoPlancarreraPersonal>();
}
